// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;

namespace TerraMap.Core.Brokers.MatchedRoutes
{
    internal interface IMatchedRouteBroker
    {
        ValueTask<MatchedRouteCapabilities> GetMatchedRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<List<MatchedRoute>> GetMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
