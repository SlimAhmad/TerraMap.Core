// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Brokers.Maps
{
    internal partial class MapBroker
    {
        private MarkerCamera markerCamera;
        private EventHandler gestureListener;

        public async ValueTask<bool> SelectIsPitchSupportedAsync() =>
            this.mapRenderer.Capabilities.IsPitchSupported;

        public async ValueTask<MarkerCamera> SelectMarkerCameraAsync() =>
            this.markerCamera;

        public async ValueTask UpdateMarkerCameraAsync(MarkerCamera markerCamera) =>
            this.markerCamera = markerCamera;

        public async ValueTask UpdateGestureHandlerAsync(Action gestureHandler)
        {
            this.mapRenderer.MapGestured -= this.gestureListener;
            this.gestureListener = gestureHandler is null ? null : (_, _) => gestureHandler();
            this.mapRenderer.MapGestured += this.gestureListener;
        }

        public ValueTask UpdateCameraAsync(MapCamera mapCamera, CancellationToken cancellationToken = default) =>
            this.mapRenderer.SetCameraAsync(mapCamera, cancellationToken: cancellationToken);

        public ValueTask UpdateFollowedFeatureAsync(
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default)
        {
            return ((IAnimatedMapRenderer)this.mapRenderer).FollowFeatureAsync(
                this.markerConfiguration.LayerId,
                mapFeatureId,
                featureCamera,
                cancellationToken);
        }

        public ValueTask DeleteFollowedFeatureAsync(CancellationToken cancellationToken = default) =>
            ((IAnimatedMapRenderer)this.mapRenderer).StopFollowingAsync(cancellationToken);
    }
}
