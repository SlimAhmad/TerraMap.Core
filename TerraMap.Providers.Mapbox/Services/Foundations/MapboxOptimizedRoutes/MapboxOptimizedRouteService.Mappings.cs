// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoTripsCode = "NoTrips";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        // Mapbox says that there is no way through the stops with a code instead of a route.
        private static OptimizedRoute MapToOptimizedRoute(MapboxTripResponse mapboxTripResponse)
        {
            if (mapboxTripResponse.Code is not SuccessCode)
            {
                return null;
            }

            return new OptimizedRoute
            {
                StopIndexes = MapToStopIndexes(mapboxTripResponse.Waypoints),
                Route = MapboxRouteMappings.MapToRoute(mapboxTripResponse.Trips[0])
            };
        }

        // Mapbox lists the stops in the order of the request, each with its place in the route.
        private static List<int> MapToStopIndexes(List<MapboxTripWaypoint> mapboxTripWaypoints)
        {
            return mapboxTripWaypoints.Index()
                .OrderBy(waypoint => waypoint.Item.WaypointIndex)
                    .Select(waypoint => waypoint.Index)
                        .ToList();
        }
    }
}
