// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Rendering.Raster
{
    public partial class RasterMapRenderer
    {
        private readonly CancellationTokenSource disposeTokenSource = new CancellationTokenSource();
        private readonly Lock tileLoaderLock = new Lock();
        private Task tileLoaders = Task.CompletedTask;
        private int tileLoaderCount;
        private long changeCount;
        private long tileRetryCount;
        private bool isDisposed;

        /// <summary>
        /// Stops the requests for tiles and releases the images.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            Task activeTileLoaders;

            lock (this.tileLoaderLock)
            {
                if (this.isDisposed)
                {
                    return;
                }

                this.isDisposed = true;
                activeTileLoaders = this.tileLoaders;
            }

            await this.disposeTokenSource.CancelAsync();
            await activeTileLoaders;
            this.disposeTokenSource.Dispose();

            if (this.serviceProvider is not null)
            {
                await this.serviceProvider.DisposeAsync();
            }

            GC.SuppressFinalize(this);
        }

        private async ValueTask ChangeCameraAsync(
            Func<ValueTask<MapCamera>> changeFunction,
            CancellationToken cancellationToken)
        {
            MapCamera mapCamera = null;

            await ChangeAsync(
                async () => mapCamera = await changeFunction(),
                cancellationToken);

            CameraChanged?.Invoke(this, new MapCameraChangedEventArgs(mapCamera));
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

            StartTileLoaders();
            Invalidated?.Invoke(this, EventArgs.Empty);
            PlacesMoved?.Invoke(this, EventArgs.Empty);
        });

        private void StartTileLoaders()
        {
            lock (this.tileLoaderLock)
            {
                this.changeCount++;

                while (this.isDisposed is false && this.tileLoaderCount < this.maximumTileRequestCount)
                {
                    this.tileLoaderCount++;
                    Task tileLoader = Task.Run(LoadTilesAsync);
                    this.tileLoaders = Task.WhenAll(this.tileLoaders, tileLoader);
                }
            }
        }

        private async Task LoadTilesAsync()
        {
            long seenChangeCount;

            do
            {
                seenChangeCount = Interlocked.Read(ref this.changeCount);
                await LoadMissingTilesAsync();
            }
            while (TryStopTileLoader(seenChangeCount) is false);
        }

        private async ValueTask LoadMissingTilesAsync()
        {
            try
            {
                while (await this.mapOrchestrationService.LoadNextTileAsync(
                    ReportTileFailure,
                    this.disposeTokenSource.Token))
                {
                    Invalidated?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception)
            {
                // The service has logged the failure. The next change of the map tries again.
            }
        }

        private void ReportTileFailure(MapTileFailure mapTileFailure)
        {
            // A server that answers can refuse the tile again, but one that can't be reached can come back,
            // for example when the device is connected to the internet again.
            if (mapTileFailure.StatusCode is null)
            {
                _ = RetryTilesLaterAsync(Interlocked.Increment(ref this.tileRetryCount));
            }

            TileFailed?.Invoke(this, new MapTileFailedEventArgs(mapTileFailure));
        }

        private async Task RetryTilesLaterAsync(long tileRetryNumber)
        {
            try
            {
                // The service must see that the delay is over, so this waits a little longer.
                await Task.Delay(this.tileRetryDelay + TimeSpan.FromMilliseconds(100), this.disposeTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            // Many tiles fail together. Only the last failure asks for all of them again.
            if (tileRetryNumber == Interlocked.Read(ref this.tileRetryCount))
            {
                StartTileLoaders();
            }
        }

        private bool TryStopTileLoader(long seenChangeCount)
        {
            lock (this.tileLoaderLock)
            {
                bool isStopping = this.isDisposed || this.changeCount == seenChangeCount;
                this.tileLoaderCount -= isStopping ? 1 : 0;

                return isStopping;
            }
        }
    }
}
