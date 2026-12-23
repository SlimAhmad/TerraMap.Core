// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal interface IOsrmMatchedRouteService
    {
        ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
