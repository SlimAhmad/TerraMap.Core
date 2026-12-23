// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Services.Orchestrations.Markers;

namespace TerraMap.Markers.Clients.Markers
{
    /// <summary>
    /// Shows markers on one map, and moves them smoothly. The app adds the images of the markers to
    /// the renderer. Dispose the client before the renderer.
    /// </summary>
    public partial class MarkerClient : IMarkerClient
    {
        private const int MaximumFramesPerSecond = 120;
        /// <inheritdoc />
        public event EventHandler FollowingStopped;

        private readonly IMarkerOrchestrationService markerOrchestrationService;
        private readonly TimeSpan frameDuration;
        private readonly SemaphoreSlim markerSemaphore = new SemaphoreSlim(initialCount: 1, maxCount: 1);
        private readonly CancellationTokenSource movementCancellationTokenSource = new CancellationTokenSource();
        private Task movementTask = Task.CompletedTask;
        private bool isMoving;
        private bool isFollowing;

        public MarkerClient(IMapRenderer mapRenderer, MarkerConfiguration markerConfiguration = null)
            : this(
                ConfigureDependencies(mapRenderer, markerConfiguration ?? new MarkerConfiguration())
                    .GetRequiredService<IMarkerOrchestrationService>(),
                markerConfiguration ?? new MarkerConfiguration())
        { }

        internal MarkerClient(
            IMarkerOrchestrationService markerOrchestrationService,
            MarkerConfiguration markerConfiguration)
        {
            this.markerOrchestrationService = markerOrchestrationService;

            int framesPerSecond =
                Math.Clamp(markerConfiguration.FramesPerSecond, min: 1, max: MaximumFramesPerSecond);

            this.frameDuration = TimeSpan.FromSeconds(1.0 / framesPerSecond);
        }

        public ValueTask AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatchAsync(async () =>
        {
            MarkerFrame markerFrame =
                await this.markerOrchestrationService.AddOrModifyMarkersAsync(markers, cancellationToken);

            if (markerFrame.IsMoving && this.isMoving is false)
            {
                this.isMoving = true;
                this.movementTask = MoveMarkersAsync(this.movementCancellationTokenSource.Token);
            }
        },
        cancellationToken);

        public ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default) =>
        TryCatchAsync(async () =>
        {
            await this.markerOrchestrationService.RemoveMarkerByIdAsync(markerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask FollowMarkerAsync(
            MarkerCamera markerCamera,
            CancellationToken cancellationToken = default) =>
        TryCatchAsync(async () =>
        {
            await this.markerOrchestrationService.FollowMarkerAsync(
                markerCamera,
                OnMapGestured,
                cancellationToken);

            this.isFollowing = true;
        },
        cancellationToken);

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
        TryCatchAsync(async () =>
        {
            await this.markerOrchestrationService.StopFollowingAsync(cancellationToken);
            this.isFollowing = false;
        },
        cancellationToken);

        public async ValueTask DisposeAsync()
        {
            await this.movementCancellationTokenSource.CancelAsync();
            await this.movementTask;
            await ReleaseMarkerAsync();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Draws the moving markers until all of them have arrived. Only one of these runs at a time.
        /// </summary>
        private async Task MoveMarkersAsync(CancellationToken cancellationToken)
        {
            using var frameTimer = new PeriodicTimer(this.frameDuration);

            try
            {
                while (this.isMoving && await frameTimer.WaitForNextTickAsync(cancellationToken))
                {
                    await RefreshMarkersAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException)
            { }
        }

        private async ValueTask RefreshMarkersAsync(CancellationToken cancellationToken)
        {
            await this.markerSemaphore.WaitAsync(cancellationToken);

            try
            {
                MarkerFrame markerFrame =
                    await this.markerOrchestrationService.RefreshMarkersAsync(cancellationToken);

                this.isMoving = markerFrame.IsMoving;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // The service has logged it. The next change of a marker starts the movement again.
                this.isMoving = false;
            }
            finally
            {
                this.markerSemaphore.Release();
            }
        }

        private async void OnMapGestured()
        {
            if (await ReleaseMarkerAsync())
            {
                FollowingStopped?.Invoke(this, EventArgs.Empty);
            }
        }

        private async ValueTask<bool> ReleaseMarkerAsync()
        {
            await this.markerSemaphore.WaitAsync();

            try
            {
                if (this.isFollowing is false)
                {
                    return false;
                }

                this.isFollowing = false;
                await this.markerOrchestrationService.StopFollowingAsync();

                return true;
            }
            catch (Exception)
            {
                // The service has logged it, and nothing waits for the result here.
                return true;
            }
            finally
            {
                this.markerSemaphore.Release();
            }
        }
    }
}
