// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Rendering.MapLibre
{
    public partial class MapLibreMapRenderer
    {
        private static readonly TimeSpan minimumFrameInterval = TimeSpan.FromMilliseconds(16);
        private readonly CancellationTokenSource disposeTokenSource = new CancellationTokenSource();
        private readonly SemaphoreSlim changeSemaphore = new SemaphoreSlim(initialCount: 1);
        private readonly SemaphoreSlim redrawSemaphore = new SemaphoreSlim(initialCount: 1);
        private readonly Lock stateLock = new Lock();
        private Task frameLoader;
        private MapCamera currentMapCamera;
        private bool isDisposed;

        /// <summary>
        /// Stops the drawing and releases MapLibre.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            Task activeFrameLoader;

            lock (this.stateLock)
            {
                if (this.isDisposed)
                {
                    return;
                }

                this.isDisposed = true;
                activeFrameLoader = this.frameLoader ?? Task.CompletedTask;
            }

            await this.disposeTokenSource.CancelAsync();
            await activeFrameLoader;
            this.disposeTokenSource.Dispose();
            await TryCatch(() => this.mapOrchestrationService.RemoveMapAsync());

            if (this.serviceProvider is not null)
            {
                await this.serviceProvider.DisposeAsync();
            }

            GC.SuppressFinalize(this);
        }

        private ValueTask ChangeAsync(Func<ValueTask> changeFunction, CancellationToken cancellationToken) =>
        TryCatch(async () =>
        {
            await this.changeSemaphore.WaitAsync(cancellationToken);

            try
            {
                await changeFunction();
            }
            finally
            {
                this.changeSemaphore.Release();
            }
        });

        private async ValueTask ChangeAsync(
            Func<ValueTask<MapCamera>> changeFunction,
            CancellationToken cancellationToken)
        {
            MapCamera mapCamera = null;

            await ChangeAsync(
                async () =>
                {
                    mapCamera = await changeFunction();
                },
                cancellationToken);

            RaiseCameraChanged(mapCamera);
        }

        private void RaiseCameraChanged(MapCamera mapCamera)
        {
            lock (this.stateLock)
            {
                if (IsSameCamera(this.currentMapCamera, mapCamera))
                {
                    return;
                }

                this.currentMapCamera = mapCamera;
            }

            CameraChanged?.Invoke(this, new MapCameraChangedEventArgs(mapCamera));
        }

        private void ReportTileFailure(MapTileFailure mapTileFailure) =>
            TileFailed?.Invoke(this, new MapTileFailedEventArgs(mapTileFailure));

        private void RequestFrame() =>
            this.redrawSemaphore.Release();

        private void StartFrameLoader()
        {
            lock (this.stateLock)
            {
                if (this.isDisposed is false)
                {
                    this.frameLoader ??= Task.Run(LoadFramesAsync);
                }
            }
        }

        private async Task LoadFramesAsync()
        {
            CancellationToken cancellationToken = this.disposeTokenSource.Token;

            while (cancellationToken.IsCancellationRequested is false)
            {
                try
                {
                    await this.redrawSemaphore.WaitAsync(cancellationToken);
                    await this.mapOrchestrationService.LoadFrameAsync(cancellationToken);
                    Invalidated?.Invoke(this, EventArgs.Empty);
                    PlacesMoved?.Invoke(this, EventArgs.Empty);
                    RaiseCameraChanged(await this.mapOrchestrationService.RetrieveCameraAsync(cancellationToken));
                    await Task.Delay(minimumFrameInterval, cancellationToken);
                }
                catch (Exception)
                {
                    // The service has logged the failure. The next change of the map tries again.
                }
            }
        }

        private static bool IsSameCamera(MapCamera firstMapCamera, MapCamera secondMapCamera)
        {
            return firstMapCamera is not null
                && firstMapCamera.Center.Latitude == secondMapCamera.Center.Latitude
                && firstMapCamera.Center.Longitude == secondMapCamera.Center.Longitude
                && firstMapCamera.Zoom == secondMapCamera.Zoom
                && firstMapCamera.Bearing == secondMapCamera.Bearing
                && firstMapCamera.Pitch == secondMapCamera.Pitch;
        }
    }
}
