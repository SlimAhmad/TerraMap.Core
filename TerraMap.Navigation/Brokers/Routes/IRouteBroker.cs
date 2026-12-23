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
    internal interface IRouteBroker
    {
        ValueTask<RouteCapabilities> GetRouteCapabilitiesAsync(CancellationToken cancellationToken = default);

        ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default);
    }
}
