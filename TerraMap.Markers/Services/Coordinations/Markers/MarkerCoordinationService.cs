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
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Services.Orchestrations.Markers;
using TerraMap.Markers.Services.Orchestrations.Routes;

namespace TerraMap.Markers.Services.Coordinations.Markers
{
    internal partial class MarkerCoordinationService : IMarkerCoordinationService
    {
        private readonly IMarkerOrchestrationService markerOrchestrationService;
        private readonly IRouteOrchestrationService routeOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public MarkerCoordinationService(
            IMarkerOrchestrationService markerOrchestrationService,
            IRouteOrchestrationService routeOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.markerOrchestrationService = markerOrchestrationService;
            this.routeOrchestrationService = routeOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<bool> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<bool> RefreshMarkersAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
