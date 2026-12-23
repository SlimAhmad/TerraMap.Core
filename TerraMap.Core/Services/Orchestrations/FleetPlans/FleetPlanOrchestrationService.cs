// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.FleetPlans;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using TerraMap.Core.Services.Foundations.Routes;

namespace TerraMap.Core.Services.Orchestrations.FleetPlans
{
    internal partial class FleetPlanOrchestrationService : IFleetPlanOrchestrationService
    {
        private readonly IFleetPlanService fleetPlanService;
        private readonly IRouteMatrixService routeMatrixService;
        private readonly IRouteService routeService;
        private readonly ILoggingBroker loggingBroker;

        public FleetPlanOrchestrationService(
            IFleetPlanService fleetPlanService,
            IRouteMatrixService routeMatrixService,
            IRouteService routeService,
            ILoggingBroker loggingBroker)
        {
            this.fleetPlanService = fleetPlanService;
            this.routeMatrixService = routeMatrixService;
            this.routeService = routeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<Coordinate> locations = GetLocations(fleetPlanRequest);

            // Without limits, the provider finds the travel times and the lines by itself.
            if (HasVehicleLimits(fleetPlanRequest) is false || locations.Count == 0)
            {
                return await this.fleetPlanService.RetrieveFleetPlanAsync(
                    fleetPlanRequest,
                    cancellationToken);
            }

            FleetPlanRequest limitedFleetPlanRequest =
                await AddRouteMatricesAsync(fleetPlanRequest, locations, cancellationToken);

            FleetPlan fleetPlan =
                await this.fleetPlanService.RetrieveFleetPlanAsync(
                    limitedFleetPlanRequest,
                    cancellationToken);

            return await AddPathsAsync(fleetPlan, fleetPlanRequest.Vehicles, cancellationToken);
        },
        cancellationToken);

        private async ValueTask<FleetPlanRequest> AddRouteMatricesAsync(
            FleetPlanRequest fleetPlanRequest,
            List<Coordinate> locations,
            CancellationToken cancellationToken)
        {
            RouteMatrixCapabilities routeMatrixCapabilities =
                await this.routeMatrixService.RetrieveRouteMatrixCapabilitiesAsync(cancellationToken);

            // Vehicles that may use the same roads share a matrix.
            List<IGrouping<object, FleetVehicle>> vehicleGroups =
                fleetPlanRequest.Vehicles.Where(vehicle => vehicle is not null)
                    .GroupBy(CreateRouteMatrixKey)
                        .ToList();

            var routeMatrices = new List<RouteMatrix>();

            foreach (IGrouping<object, FleetVehicle> vehicleGroup in vehicleGroups)
            {
                RouteMatrix routeMatrix =
                    await RetrieveRouteMatrixAsync(
                        locations,
                        vehicleGroup.First(),
                        routeMatrixCapabilities,
                        cancellationToken);

                routeMatrices.Add(routeMatrix);
            }

            List<object> routeMatrixKeys = vehicleGroups.ConvertAll(vehicleGroup => vehicleGroup.Key);

            return new FleetPlanRequest
            {
                Vehicles = fleetPlanRequest.Vehicles.ConvertAll(vehicle =>
                    WithRouteMatrixIndex(vehicle, routeMatrixKeys)),

                Jobs = fleetPlanRequest.Jobs,
                Locations = locations,
                RouteMatrices = routeMatrices
            };
        }

        // Providers limit how many places a request can have, so big matrices are put together from blocks.
        private async ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            List<Coordinate> locations,
            FleetVehicle fleetVehicle,
            RouteMatrixCapabilities routeMatrixCapabilities,
            CancellationToken cancellationToken)
        {
            int blockSize = GetBlockSize(routeMatrixCapabilities, locations.Count);
            List<(int Index, Coordinate[] Locations)> blocks = locations.Chunk(blockSize).Index().ToList();
            var cells = new List<RouteMatrixCell>();

            foreach ((int originBlockIndex, Coordinate[] origins) in blocks)
            {
                foreach ((int destinationBlockIndex, Coordinate[] destinations) in blocks)
                {
                    var routeMatrixRequest = new RouteMatrixRequest
                    {
                        Origins = [.. origins],
                        Destinations = [.. destinations],
                        Profile = fleetVehicle.Profile,
                        Vehicle = fleetVehicle.RouteVehicle
                    };

                    RouteMatrix routeMatrix =
                        await this.routeMatrixService.RetrieveRouteMatrixAsync(
                            routeMatrixRequest,
                            cancellationToken);

                    cells.AddRange(routeMatrix.Cells.Select(cell =>
                        MoveCell(
                            cell,
                            firstOriginIndex: originBlockIndex * blockSize,
                            firstDestinationIndex: destinationBlockIndex * blockSize)));
                }
            }

            return new RouteMatrix { Cells = cells };
        }

        private async ValueTask<FleetPlan> AddPathsAsync(
            FleetPlan fleetPlan,
            List<FleetVehicle> fleetVehicles,
            CancellationToken cancellationToken)
        {
            RouteCapabilities routeCapabilities =
                await this.routeService.RetrieveRouteCapabilitiesAsync(cancellationToken);

            foreach (FleetRoute fleetRoute in fleetPlan.Routes)
            {
                FleetVehicle fleetVehicle =
                    fleetVehicles.Find(vehicle => vehicle.Id == fleetRoute.VehicleId);

                await AddPathAsync(fleetRoute, fleetVehicle, routeCapabilities, cancellationToken);
            }

            return fleetPlan;
        }

        private async ValueTask AddPathAsync(
            FleetRoute fleetRoute,
            FleetVehicle fleetVehicle,
            RouteCapabilities routeCapabilities,
            CancellationToken cancellationToken)
        {
            List<Coordinate> waypoints = GetWaypoints(fleetRoute);
            int legCount = GetMaximumLegCount(routeCapabilities, waypoints.Count);
            var coordinates = new List<Coordinate>();
            fleetRoute.DistanceInMeters = 0;

            // Each part starts where the one before it ends.
            for (int index = 0; index < waypoints.Count - 1; index += legCount)
            {
                var routeRequest = new RouteRequest
                {
                    Waypoints = waypoints.Skip(index).Take(legCount + 1).ToList(),
                    Profile = fleetVehicle.Profile,
                    Vehicle = fleetVehicle.RouteVehicle
                };

                List<Route> routes =
                    await this.routeService.RetrieveRoutesAsync(routeRequest, cancellationToken);

                Route route = routes.First();
                coordinates.AddRange(route.Path.Coordinates.Skip(coordinates.Count > 0 ? 1 : 0));
                fleetRoute.DistanceInMeters += route.DistanceInMeters;
            }

            if (coordinates.Count > 0)
            {
                fleetRoute.Path = new LineString { Coordinates = coordinates };
            }
        }
    }
}
