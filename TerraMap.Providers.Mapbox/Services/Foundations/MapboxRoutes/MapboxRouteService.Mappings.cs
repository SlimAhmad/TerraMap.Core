// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        // Mapbox has no alternatives on foot.
        private static bool IsAlternativesPossible(RouteRequest routeRequest) =>
            routeRequest.IsAlternativesIncluded && routeRequest.Profile is not RouteProfile.Walking;

        // Mapbox says that there is no way through the waypoints with a code instead of a route.
        private static List<Route> MapToRoutes(MapboxRouteResponse mapboxRouteResponse)
        {
            return mapboxRouteResponse.Code is SuccessCode
                ? mapboxRouteResponse.Routes.Select(MapboxRouteMappings.MapToRoute).ToList()
                : [];
        }
    }
}
