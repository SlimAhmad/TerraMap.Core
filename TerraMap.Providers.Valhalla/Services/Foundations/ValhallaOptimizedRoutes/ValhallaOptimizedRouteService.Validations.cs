// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService
    {
        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullValhallaOptimizedRouteRequestException(
                    message: "Valhalla optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestOnRetrieve(OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);
        }
    }
}
