// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes
{
    internal partial class OsrmOptimizedRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoTripsCode = "NoTrips";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        // OSRM says that there is no way through the stops with a code instead of a route.
        private static OptimizedRoute MapToOptimizedRoute(OsrmTripResponse osrmTripResponse)
        {
            if (osrmTripResponse.Code is not SuccessCode)
            {
                return null;
            }

            return new OptimizedRoute
            {
                StopIndexes = MapToStopIndexes(osrmTripResponse.Waypoints),
                Route = OsrmRouteMappings.MapToRoute(osrmTripResponse.Trips[0])
            };
        }

        // OSRM lists the stops in the order of the request, each with its place in the route.
        private static List<int> MapToStopIndexes(List<OsrmTripWaypoint> osrmTripWaypoints)
        {
            return osrmTripWaypoints.Index()
                .OrderBy(waypoint => waypoint.Item.WaypointIndex)
                    .Select(waypoint => waypoint.Index)
                        .ToList();
        }
    }
}
