// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Core.Brokers.RouteMatrices
{
    internal class RouteMatrixBroker : IRouteMatrixBroker
    {
        private readonly IRouteMatrixProvider routeMatrixProvider;

        public RouteMatrixBroker(IRouteMatrixProvider routeMatrixProvider = null) =>
            this.routeMatrixProvider = routeMatrixProvider;

        public async ValueTask<RouteMatrixCapabilities> GetRouteMatrixCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.routeMatrixProvider?.Capabilities;
        }

        public async ValueTask<RouteMatrix> GetRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.routeMatrixProvider.GetRouteMatrixAsync(routeMatrixRequest, cancellationToken);
        }
    }
}
