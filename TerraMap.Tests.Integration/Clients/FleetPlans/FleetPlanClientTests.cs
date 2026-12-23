// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Valhalla;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Vroom;
using TerraMap.Providers.Vroom.Models.Configurations;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Clients.FleetPlans
{
    [Collection(nameof(MapServerCollection))]
    public sealed class FleetPlanClientTests : IAsyncDisposable
    {
        private static readonly DateTimeOffset morning = new DateTimeOffset(
            year: 2026,
            month: 12,
            day: 23,
            hour: 8,
            minute: 0,
            second: 0,
            offset: TimeSpan.FromHours(1));

        private readonly VroomFleetPlanProvider vroomFleetPlanProvider;
        private readonly ValhallaRouteMatrixProvider valhallaRouteMatrixProvider;
        private readonly ValhallaRouteProvider valhallaRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public FleetPlanClientTests(MapServerBroker mapServerBroker)
        {
            var vroomConfiguration = new VroomConfiguration();
            vroomConfiguration.ServerUrl = mapServerBroker.VroomUrl;
            this.vroomFleetPlanProvider = new VroomFleetPlanProvider(vroomConfiguration);
            var valhallaConfiguration = new ValhallaConfiguration();
            valhallaConfiguration.ServerUrl = mapServerBroker.ValhallaUrl;
            this.valhallaRouteMatrixProvider = new ValhallaRouteMatrixProvider(valhallaConfiguration);
            this.valhallaRouteProvider = new ValhallaRouteProvider(valhallaConfiguration);

            this.terraMapClient = new TerraMapClient(new TerraMapConfiguration
            {
                FleetPlanProvider = this.vroomFleetPlanProvider,
                RouteMatrixProvider = this.valhallaRouteMatrixProvider,
                RouteProvider = this.valhallaRouteProvider
            });
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.vroomFleetPlanProvider.Dispose();
            this.valhallaRouteMatrixProvider.Dispose();
            this.valhallaRouteProvider.Dispose();
        }

        [Fact]
        public async Task ShouldKeepHighTruckOfFleetAwayFromLowBridgeAsync()
        {
            // given
            var highTruckLimits = new RouteVehicle { HeightInMeters = 3.8, WeightInTonnes = 7.5 };

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles =
                [
                    CreateFleetVehicle(id: "van", RouteProfile.Driving, routeVehicle: null),
                    CreateFleetVehicle(id: "truck", RouteProfile.Trucking, highTruckLimits)
                ],

                // Each vehicle can do one of them, and both are at the same place.
                Jobs = [CreateDelivery("van"), CreateDelivery("truck")]
            };

            // when
            FleetPlan actualFleetPlan =
                await this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                    fleetPlanRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.UnassignedJobIds.Should().BeEmpty();

            FleetRoute vanRoute =
                actualFleetPlan.Routes.Single(fleetRoute => fleetRoute.VehicleId == "van");

            FleetRoute truckRoute =
                actualFleetPlan.Routes.Single(fleetRoute => fleetRoute.VehicleId == "truck");

            // The bridge is the short way, three blocks of 219 m and a bit.
            vanRoute.DistanceInMeters.Should().BeInRange(600, 850);
            truckRoute.DistanceInMeters.Should().BeGreaterThan(900);
            truckRoute.Path.Coordinates.Should().HaveCountGreaterThan(2);
            truckRoute.Duration.Should().BeGreaterThan(vanRoute.Duration);

            truckRoute.Stops.Should().ContainSingle(stop => stop.Type == FleetRouteStopType.Break);
        }

        private static FleetVehicle CreateFleetVehicle(
            string id,
            RouteProfile routeProfile,
            RouteVehicle routeVehicle)
        {
            return new FleetVehicle
            {
                Id = id,
                Start = CreateCoordinate(column: 1),
                Profile = routeProfile,
                RouteVehicle = routeVehicle,
                WorkingHours = new TimeWindow { Start = morning, End = morning.AddHours(8) },
                Breaks = [new FleetBreak { Duration = TimeSpan.FromMinutes(30) }],
                Skills = [id]
            };
        }

        private static FleetJob CreateDelivery(string skill)
        {
            return new FleetJob
            {
                Id = $"parcel of {skill}",
                Delivery = new FleetStop { Location = CreateCoordinate(column: 4) },
                Skills = [skill]
            };
        }

        // Just beside the street with the low bridge.
        private static Coordinate CreateCoordinate(double column)
        {
            return new Coordinate
            {
                Latitude = OsmFileBroker.GetLatitude(OsmFileBroker.LowBridgeStreetRow - 0.25),
                Longitude = OsmFileBroker.GetLongitude(column)
            };
        }
    }
}
