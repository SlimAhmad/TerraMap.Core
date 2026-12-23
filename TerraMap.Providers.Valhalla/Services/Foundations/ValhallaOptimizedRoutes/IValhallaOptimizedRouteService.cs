// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal interface IValhallaOptimizedRouteService
    {
        ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
