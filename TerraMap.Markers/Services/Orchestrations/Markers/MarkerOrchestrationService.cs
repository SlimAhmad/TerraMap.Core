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
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Services.Foundations.MarkerLayers;
using TerraMap.Markers.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Services.Orchestrations.Markers
{
    internal partial class MarkerOrchestrationService : IMarkerOrchestrationService
    {
        private readonly IMarkerMovementService markerMovementService;
        private readonly IMarkerLayerService markerLayerService;
        private readonly ILoggingBroker loggingBroker;

        public MarkerOrchestrationService(
            IMarkerMovementService markerMovementService,
            IMarkerLayerService markerLayerService,
            ILoggingBroker loggingBroker)
        {
            this.markerMovementService = markerMovementService;
            this.markerLayerService = markerLayerService;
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
    }
}
