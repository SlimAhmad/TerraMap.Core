// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService
    {
        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullOsrmRouteRequestException(message: "OSRM route request is null.");
            }
        }

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);
        }
    }
}
