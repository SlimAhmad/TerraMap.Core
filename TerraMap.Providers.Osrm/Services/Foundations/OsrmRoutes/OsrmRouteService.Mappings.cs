// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        // OSRM says that there is no way through the waypoints with a code instead of a route.
        private static List<Route> MapToRoutes(OsrmRouteResponse osrmRouteResponse)
        {
            return osrmRouteResponse.Code is SuccessCode
                ? osrmRouteResponse.Routes.Select(OsrmRouteMappings.MapToRoute).ToList()
                : [];
        }
    }
}
