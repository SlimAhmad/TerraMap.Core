// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;

namespace TerraMap.Core.Brokers.OptimizedRoutes
{
    internal interface IOptimizedRouteBroker
    {
        ValueTask<OptimizedRouteCapabilities> GetOptimizedRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<OptimizedRoute> GetOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
