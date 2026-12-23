// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal interface IValhallaRouteService
    {
        ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default);
    }
}
