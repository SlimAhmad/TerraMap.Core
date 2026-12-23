// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService : IMapboxRouteService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxRouteService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
