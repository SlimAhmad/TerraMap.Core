// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Navigation.Brokers.Routes
{
    internal class RouteBroker : IRouteBroker
    {
        private readonly IRouteProvider routeProvider;

        public RouteBroker(IRouteProvider routeProvider = null) =>
            this.routeProvider = routeProvider;

        public async ValueTask<RouteCapabilities> GetRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.routeProvider?.Capabilities;
        }

        public async ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.routeProvider.GetRoutesAsync(routeRequest, cancellationToken);
        }
    }
}
