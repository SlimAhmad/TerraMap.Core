// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Core.Brokers.RouteMatrices
{
    internal interface IRouteMatrixBroker
    {
        ValueTask<RouteMatrixCapabilities> GetRouteMatrixCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<RouteMatrix> GetRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default);
    }
}
