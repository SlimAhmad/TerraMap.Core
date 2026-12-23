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
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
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
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            MarkerFrame markerFrame =
                await this.markerOrchestrationService.AddOrModifyMarkersAsync(markers, cancellationToken);

            await ModifyRoutesAsync(markerFrame, markerFrame.MovementDuration, cancellationToken);

            return markerFrame.IsMoving;
        },
        cancellationToken);

        public ValueTask<bool> RefreshMarkersAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            MarkerFrame markerFrame =
                await this.markerOrchestrationService.RefreshMarkersAsync(cancellationToken);

            await ModifyRoutesAsync(markerFrame, markerFrame.MovementDuration, cancellationToken);

            return markerFrame.IsMoving;
        },
        cancellationToken);

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.markerOrchestrationService.RemoveMarkerByIdAsync(markerId, cancellationToken);
            await this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(markerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.routeOrchestrationService.AddOrModifyRouteAsync(markerRoute, cancellationToken);

            MarkerFrame markerFrame =
                await this.markerOrchestrationService.RetrieveCurrentMarkerFrameAsync(cancellationToken);

            await ModifyRoutesAsync(markerFrame, TimeSpan.Zero, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(markerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            await this.markerOrchestrationService.FollowMarkerAsync(
                markerCamera,
                gestureHandler,
                cancellationToken);
        },
        cancellationToken);

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.markerOrchestrationService.StopFollowingAsync(cancellationToken);
        },
        cancellationToken);

        private async ValueTask ModifyRoutesAsync(
            MarkerFrame markerFrame,
            TimeSpan movementDuration,
            CancellationToken cancellationToken)
        {
            await this.routeOrchestrationService.ModifyRoutesAsync(
                markerFrame.Markers,
                movementDuration,
                cancellationToken);
        }
    }
}
