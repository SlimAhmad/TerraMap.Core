// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;

namespace TerraMap.Core.Brokers.OptimizedRoutes
{
    internal class OptimizedRouteBroker : IOptimizedRouteBroker
    {
        private readonly IOptimizedRouteProvider optimizedRouteProvider;

        public OptimizedRouteBroker(IOptimizedRouteProvider optimizedRouteProvider = null) =>
            this.optimizedRouteProvider = optimizedRouteProvider;

        public async ValueTask<OptimizedRouteCapabilities> GetOptimizedRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.optimizedRouteProvider?.Capabilities;
        }

        public async ValueTask<OptimizedRoute> GetOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.optimizedRouteProvider.GetOptimizedRouteAsync(optimizedRouteRequest, cancellationToken);
        }
    }
}
