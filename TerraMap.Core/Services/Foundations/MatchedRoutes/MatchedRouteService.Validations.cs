// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Services.Foundations.MatchedRoutes
{
    internal partial class MatchedRouteService
    {
        private static void ValidateMatchedRouteRequestOnRetrieve(MatchedRouteRequest matchedRouteRequest)
        {
            ValidateMatchedRouteRequestIsNotNull(matchedRouteRequest);
        }

        private static void ValidateMatchedRouteRequestIsNotNull(MatchedRouteRequest matchedRouteRequest)
        {
            if (matchedRouteRequest is null)
            {
                throw new NullMatchedRouteRequestException(message: "Matched route request is null.");
            }
        }
    }
}
