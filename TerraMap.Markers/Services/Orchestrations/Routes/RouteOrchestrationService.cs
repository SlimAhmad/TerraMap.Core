// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Services.Foundations.RouteLayers;
using TerraMap.Markers.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Orchestrations.Routes
{
    internal partial class RouteOrchestrationService : IRouteOrchestrationService
    {
        private readonly IRouteProgressService routeProgressService;
        private readonly IRouteLayerService routeLayerService;
        private readonly ILoggingBroker loggingBroker;

        public RouteOrchestrationService(
            IRouteProgressService routeProgressService,
            IRouteLayerService routeLayerService,
            ILoggingBroker loggingBroker)
        {
            this.routeProgressService = routeProgressService;
            this.routeLayerService = routeLayerService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask ModifyRoutesAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
