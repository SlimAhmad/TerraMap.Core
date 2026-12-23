// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService
    {
        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullMapboxOptimizedRouteRequestException(
                    message: "Mapbox optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestOnRetrieve(OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);
        }
    }
}
