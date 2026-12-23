// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService
    {
        private static void ValidateMatchedRouteRequestIsNotNull(MatchedRouteRequest matchedRouteRequest)
        {
            if (matchedRouteRequest is null)
            {
                throw new NullOsrmMatchedRouteRequestException(message: "OSRM matched route request is null.");
            }
        }

        private static void ValidateMatchedRouteRequestOnRetrieve(MatchedRouteRequest matchedRouteRequest)
        {
            ValidateMatchedRouteRequestIsNotNull(matchedRouteRequest);
        }
    }
}
