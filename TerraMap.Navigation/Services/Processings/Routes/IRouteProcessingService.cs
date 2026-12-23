// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Navigation.Services.Processings.Routes
{
    internal interface IRouteProcessingService
    {
        ValueTask<Route> RetrieveFastestRouteAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default);
    }
}
