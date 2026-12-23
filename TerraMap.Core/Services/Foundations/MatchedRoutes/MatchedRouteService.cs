// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.MatchedRoutes;

namespace TerraMap.Core.Services.Foundations.MatchedRoutes
{
    internal partial class MatchedRouteService : IMatchedRouteService
    {
        private readonly IMatchedRouteBroker matchedRouteBroker;
        private readonly ILoggingBroker loggingBroker;

        public MatchedRouteService(IMatchedRouteBroker matchedRouteBroker, ILoggingBroker loggingBroker)
        {
            this.matchedRouteBroker = matchedRouteBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMatchedRouteRequestOnRetrieve(matchedRouteRequest);

            MatchedRouteCapabilities matchedRouteCapabilities =
                await this.matchedRouteBroker.GetMatchedRouteCapabilitiesAsync(cancellationToken);

            ValidateMatchedRouteRequestIsSupported(matchedRouteRequest, matchedRouteCapabilities);

            List<MatchedRoute> matchedRoutes =
                await this.matchedRouteBroker.GetMatchedRoutesAsync(matchedRouteRequest, cancellationToken);

            ValidateMatchedRoutesExist(matchedRoutes);

            return matchedRoutes;
        }, cancellationToken);
    }
}
