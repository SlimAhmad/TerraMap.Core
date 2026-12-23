// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers;

namespace TerraMap.Markers.Services.Foundations.MarkerLayers
{
    internal partial class MarkerLayerService : IMarkerLayerService
    {
        private readonly IMapBroker mapBroker;
        private readonly ILoggingBroker loggingBroker;

        public MarkerLayerService(IMapBroker mapBroker, ILoggingBroker loggingBroker)
        {
            this.mapBroker = mapBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<bool> RetrieveIsAnimatedAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask ModifyAllMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask ModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
