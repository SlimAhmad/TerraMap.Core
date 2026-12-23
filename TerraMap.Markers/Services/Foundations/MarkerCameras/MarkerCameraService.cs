// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers;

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
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkerCameraOnFollow(markerCamera, gestureHandler);
            await ValidatePitchIsSupportedAsync(markerCamera);
            await this.mapBroker.UpdateMarkerCameraAsync(markerCamera);
            await this.mapBroker.UpdateGestureHandlerAsync(gestureHandler);

            if (await this.mapBroker.SelectIsAnimatedAsync())
            {
                await this.mapBroker.UpdateFollowedFeatureAsync(
                    markerCamera.MarkerId,
                    CreateFeatureCamera(markerCamera),
                    cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask ModifyCameraAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkers(markers);
            MarkerCamera markerCamera = await this.mapBroker.SelectMarkerCameraAsync();
            MarkerAnnotation maybeMarker = markers.Find(marker => marker.Id == markerCamera?.MarkerId);

            if (maybeMarker is not null)
            {
                await this.mapBroker.UpdateCameraAsync(
                    CreateMapCamera(markerCamera, maybeMarker),
                    cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.mapBroker.UpdateMarkerCameraAsync(markerCamera: null);
            await this.mapBroker.UpdateGestureHandlerAsync(gestureHandler: null);

            if (await this.mapBroker.SelectIsAnimatedAsync())
            {
                await this.mapBroker.DeleteFollowedFeatureAsync(cancellationToken);
            }
        },
        cancellationToken);

        private static FeatureCamera CreateFeatureCamera(MarkerCamera markerCamera)
        {
            return new FeatureCamera
            {
                Zoom = markerCamera.Zoom,
                Pitch = markerCamera.Pitch,
                BearingPropertyName = markerCamera.IsHeadingUp ? MarkerPropertyNames.Rotation : null
            };
        }

        private static MapCamera CreateMapCamera(MarkerCamera markerCamera, MarkerAnnotation marker)
        {
            return new MapCamera
            {
                Center = marker.Coordinate,
                Zoom = markerCamera.Zoom,
                Bearing = markerCamera.IsHeadingUp ? marker.Rotation ?? 0 : 0,
                Pitch = markerCamera.Pitch
            };
        }
    }
}
