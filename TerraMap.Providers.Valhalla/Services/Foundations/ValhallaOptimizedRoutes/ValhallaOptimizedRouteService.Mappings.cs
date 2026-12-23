// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoTripsCode = "NoTrips";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";
        private const string ResponseFormat = "osrm";
        private const string ResponseShapeFormat = "geojson";

        private static ValhallaRouteRequest MapToValhallaRouteRequest(OptimizedRouteRequest optimizedRouteRequest)
        {
            return new ValhallaRouteRequest
            {
                Locations = MapToValhallaLocations(optimizedRouteRequest),
                Costing = ValhallaRouteMappings.MapToCosting(optimizedRouteRequest.Profile),
                Language = optimizedRouteRequest.Language,
                Format = ResponseFormat,
                ShapeFormat = ResponseShapeFormat
            };
        }

        // Valhalla always ends at the last location, so a round trip repeats the first one there.
        private static List<ValhallaLocation> MapToValhallaLocations(OptimizedRouteRequest optimizedRouteRequest)
        {
            List<Coordinate> stops = optimizedRouteRequest.Stops;
            IEnumerable<Coordinate> visits = optimizedRouteRequest.IsRoundTrip ? stops.Append(stops[0]) : stops;

            return visits.Select(ValhallaRouteMappings.MapToValhallaLocation).ToList();
        }

        // Valhalla says that there is no way through the stops with a code instead of a route.
        private static OptimizedRoute MapToOptimizedRoute(
            ValhallaTripResponse valhallaTripResponse,
            int stopCount)
        {
            if (valhallaTripResponse.Code is not SuccessCode)
            {
                return null;
            }

            return new OptimizedRoute
            {
                StopIndexes = MapToStopIndexes(valhallaTripResponse.Waypoints, stopCount),
                Route = ValhallaRouteMappings.MapToRoute(valhallaTripResponse.Routes[0])
            };
        }

        // Valhalla lists the stops in the order of the request, each with its place in the route.
        private static List<int> MapToStopIndexes(List<ValhallaTripWaypoint> valhallaTripWaypoints, int stopCount)
        {
            return valhallaTripWaypoints.Take(stopCount).Index()
                .OrderBy(waypoint => waypoint.Item.WaypointIndex)
                    .Select(waypoint => waypoint.Index)
                        .ToList();
        }
    }
}
