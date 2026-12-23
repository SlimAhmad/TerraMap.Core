// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Services.Orchestrations.FleetPlans
{
    internal partial class FleetPlanOrchestrationService
    {
        // The fleet plan service checks the request, so parts of it can still be missing here.
        private static bool HasVehicleLimits(FleetPlanRequest fleetPlanRequest)
        {
            return fleetPlanRequest?.Vehicles?.Exists(vehicle =>
                vehicle?.RouteMatrixIndex is null && HasLimits(vehicle?.RouteVehicle)) is true;
        }

        private static bool HasLimits(RouteVehicle routeVehicle)
        {
            return routeVehicle is not null
                && (routeVehicle.HeightInMeters
                    ?? routeVehicle.WidthInMeters
                    ?? routeVehicle.LengthInMeters
                    ?? routeVehicle.WeightInTonnes
                    ?? routeVehicle.AxleLoadInTonnes) is not null

                || routeVehicle?.IsCarryingHazardousGoods is true;
        }

        private static List<Coordinate> GetLocations(FleetPlanRequest fleetPlanRequest)
        {
            IEnumerable<Coordinate> vehicleLocations =
                (fleetPlanRequest?.Vehicles ?? []).SelectMany(vehicle =>
                    new[] { vehicle?.Start, vehicle?.End });

            IEnumerable<Coordinate> jobLocations =
                (fleetPlanRequest?.Jobs ?? []).SelectMany(job =>
                    new[] { job?.Pickup?.Location, job?.Delivery?.Location });

            return vehicleLocations.Concat(jobLocations)
                .Where(location => location is not null)
                    .DistinctBy(location => (location.Latitude, location.Longitude))
                        .ToList();
        }

        private static object CreateRouteMatrixKey(FleetVehicle fleetVehicle)
        {
            RouteVehicle routeVehicle = fleetVehicle.RouteVehicle;

            return (
                fleetVehicle.Profile,
                routeVehicle?.HeightInMeters,
                routeVehicle?.WidthInMeters,
                routeVehicle?.LengthInMeters,
                routeVehicle?.WeightInTonnes,
                routeVehicle?.AxleLoadInTonnes,
                routeVehicle?.IsCarryingHazardousGoods is true);
        }

        // The request belongs to the app, so its vehicles are copied instead of changed.
        private static FleetVehicle WithRouteMatrixIndex(
            FleetVehicle fleetVehicle,
            List<object> routeMatrixKeys)
        {
            return fleetVehicle is null
                ? null
                : new FleetVehicle
                {
                    Id = fleetVehicle.Id,
                    Start = fleetVehicle.Start,
                    End = fleetVehicle.End,
                    Profile = fleetVehicle.Profile,
                    RouteVehicle = fleetVehicle.RouteVehicle,
                    RouteMatrixIndex = routeMatrixKeys.IndexOf(CreateRouteMatrixKey(fleetVehicle)),
                    WorkingHours = fleetVehicle.WorkingHours,
                    Breaks = fleetVehicle.Breaks,
                    Capacities = fleetVehicle.Capacities,
                    Skills = fleetVehicle.Skills,
                    MaximumStopCount = fleetVehicle.MaximumStopCount
                };
        }

        // Origins and destinations count together. Without a provider, the service tells what is missing.
        private static int GetBlockSize(RouteMatrixCapabilities routeMatrixCapabilities, int locationCount)
        {
            return routeMatrixCapabilities is null
                ? locationCount
                : Math.Max(1, routeMatrixCapabilities.MaximumCoordinateCount / 2);
        }

        private static RouteMatrixCell MoveCell(
            RouteMatrixCell cell,
            int firstOriginIndex,
            int firstDestinationIndex)
        {
            return new RouteMatrixCell
            {
                OriginIndex = firstOriginIndex + cell.OriginIndex,
                DestinationIndex = firstDestinationIndex + cell.DestinationIndex,
                DistanceInMeters = cell.DistanceInMeters,
                Duration = cell.Duration
            };
        }

        // A break has no place, and several jobs can be at one place.
        private static List<Coordinate> GetWaypoints(FleetRoute fleetRoute)
        {
            var waypoints = new List<Coordinate>();

            foreach (FleetRouteStop fleetRouteStop in fleetRoute.Stops)
            {
                Coordinate location = fleetRouteStop.Location;
                Coordinate lastWaypoint = waypoints.LastOrDefault();

                if (location is not null
                    && (location.Latitude, location.Longitude)
                        != (lastWaypoint?.Latitude, lastWaypoint?.Longitude))
                {
                    waypoints.Add(location);
                }
            }

            return waypoints;
        }

        private static int GetMaximumLegCount(RouteCapabilities routeCapabilities, int waypointCount) =>
            Math.Max(1, (routeCapabilities?.MaximumWaypointCount ?? waypointCount) - 1);
    }
}
