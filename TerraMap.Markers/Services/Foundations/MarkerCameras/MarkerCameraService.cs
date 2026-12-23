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
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Services.Foundations.MarkerCameras
{
    internal partial class MarkerCameraService : IMarkerCameraService
    {
        private readonly IMapBroker mapBroker;
        private readonly ILoggingBroker loggingBroker;

        public MarkerCameraService(IMapBroker mapBroker, ILoggingBroker loggingBroker)
        {
            this.mapBroker = mapBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask ModifyCameraAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
