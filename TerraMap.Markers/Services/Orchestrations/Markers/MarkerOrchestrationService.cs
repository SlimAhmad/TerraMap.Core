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
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Services.Foundations.MarkerCameras;
using TerraMap.Markers.Services.Foundations.MarkerLayers;
using TerraMap.Markers.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Services.Orchestrations.Markers
{
    internal partial class MarkerOrchestrationService : IMarkerOrchestrationService
    {
        private readonly IMarkerMovementService markerMovementService;
        private readonly IMarkerLayerService markerLayerService;
        private readonly IMarkerCameraService markerCameraService;
        private readonly ILoggingBroker loggingBroker;

        public MarkerOrchestrationService(
            IMarkerMovementService markerMovementService,
            IMarkerLayerService markerLayerService,
            IMarkerCameraService markerCameraService,
            ILoggingBroker loggingBroker)
        {
            this.markerMovementService = markerMovementService;
            this.markerLayerService = markerLayerService;
            this.markerCameraService = markerCameraService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<MarkerFrame> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            MarkerFrame markerFrame =
                await this.markerMovementService.AddOrModifyMarkersAsync(markers, cancellationToken);

            if (await this.markerLayerService.RetrieveIsAnimatedAsync(cancellationToken))
            {
                await this.markerLayerService.ModifyMarkersAsync(
                    markerFrame.Markers,
                    markerFrame.MovementDuration,
                    cancellationToken);

                // The map moves the markers itself, so nothing has to refresh them.
                markerFrame.IsMoving = false;

                return markerFrame;
            }

            return await ShowCurrentMarkersAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MarkerFrame> RefreshMarkersAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await ShowCurrentMarkersAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MarkerFrame> RetrieveCurrentMarkerFrameAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.markerMovementService.RetrieveCurrentMarkerFrameAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.markerMovementService.RemoveMarkerByIdAsync(markerId, cancellationToken);

            if (await this.markerLayerService.RetrieveIsAnimatedAsync(cancellationToken))
            {
                await this.markerLayerService.RemoveMarkerByIdAsync(markerId, cancellationToken);
            }
            else
            {
                await ShowCurrentMarkersAsync(cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.markerCameraService.FollowMarkerAsync(markerCamera, gestureHandler, cancellationToken);

            if (await this.markerLayerService.RetrieveIsAnimatedAsync(cancellationToken) is false)
            {
                MarkerFrame markerFrame =
                    await this.markerMovementService.RetrieveCurrentMarkerFrameAsync(cancellationToken);

                await this.markerCameraService.ModifyCameraAsync(markerFrame.Markers, cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.markerCameraService.StopFollowingAsync(cancellationToken);
        },
        cancellationToken);

        private async ValueTask<MarkerFrame> ShowCurrentMarkersAsync(CancellationToken cancellationToken)
        {
            MarkerFrame markerFrame =
                await this.markerMovementService.RetrieveCurrentMarkerFrameAsync(cancellationToken);

            await this.markerLayerService.ModifyAllMarkersAsync(markerFrame.Markers, cancellationToken);
            await this.markerCameraService.ModifyCameraAsync(markerFrame.Markers, cancellationToken);

            return markerFrame;
        }
    }
}
