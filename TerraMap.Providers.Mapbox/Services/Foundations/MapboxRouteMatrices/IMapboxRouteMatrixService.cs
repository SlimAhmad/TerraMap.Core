// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal interface IMapboxRouteMatrixService
    {
        ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default);
    }
}
