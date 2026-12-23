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
    internal class MatchedRouteBroker : IMatchedRouteBroker
    {
        private readonly IMatchedRouteProvider matchedRouteProvider;

        public MatchedRouteBroker(IMatchedRouteProvider matchedRouteProvider = null) =>
            this.matchedRouteProvider = matchedRouteProvider;

        public async ValueTask<MatchedRouteCapabilities> GetMatchedRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.matchedRouteProvider?.Capabilities;
        }

        public async ValueTask<List<MatchedRoute>> GetMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.matchedRouteProvider.GetMatchedRoutesAsync(matchedRouteRequest, cancellationToken);
        }
    }
}
