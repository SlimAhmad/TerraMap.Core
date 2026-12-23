// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal interface IOsrmRouteMatrixService
    {
        ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default);
    }
}
