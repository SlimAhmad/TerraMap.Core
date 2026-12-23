// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService : IMapboxOptimizedRouteService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxOptimizedRouteService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
