// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes
{
    internal partial class OsrmOptimizedRouteService
    {
        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullOsrmOptimizedRouteRequestException(
                    message: "OSRM optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestOnRetrieve(OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);
        }
    }
}
