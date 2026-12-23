// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Services.Foundations.OptimizedRoutes
{
    internal partial class OptimizedRouteService
    {
        private const int MinimumStopCount = 2;

        private static void ValidateOptimizedRouteRequestOnRetrieve(
            OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);
        }

        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullOptimizedRouteRequestException(message: "Optimized route request is null.");
            }
        }
    }
}
