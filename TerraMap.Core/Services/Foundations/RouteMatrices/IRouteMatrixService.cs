// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Core.Services.Foundations.RouteMatrices
{
    internal interface IRouteMatrixService
    {
        ValueTask<RouteMatrixCapabilities> RetrieveRouteMatrixCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default);
    }
}
