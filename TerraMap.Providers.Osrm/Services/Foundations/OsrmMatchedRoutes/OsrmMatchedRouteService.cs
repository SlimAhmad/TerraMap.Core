// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService : IOsrmMatchedRouteService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmMatchedRouteService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
