// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor
{
    public abstract partial class WebMapRenderer
    {
        private readonly SemaphoreSlim changeSemaphore = new SemaphoreSlim(initialCount: 1);
        private MapCamera currentMapCamera;
        private int reportedCameraCount;
        private bool isDisposed;

        /// <summary>
        /// Removes the map from the page.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            if (this.isDisposed)
            {
                return;
            }

            this.isDisposed = true;

            await ChangeAsync(
                () => this.mapOrchestrationService.RemoveMapAsync(),
                CancellationToken.None);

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
            int previousCameraCount = this.reportedCameraCount;

            await ChangeAsync(
                async () =>
                {
                    mapCamera = await changeFunction();
                },
                cancellationToken);

            // A camera that the map reported in the meantime can be newer than the returned one.
            if (this.reportedCameraCount == previousCameraCount)
            {
                RaiseCameraChanged(mapCamera);
            }
        }

        private void ReportTileFailure(MapTileFailure mapTileFailure) =>
            TileFailed?.Invoke(this, new MapTileFailedEventArgs(mapTileFailure));

        private void ReportGesture() =>
            MapGestured?.Invoke(this, EventArgs.Empty);

        private void ReportCamera(MapCamera mapCamera)
        {
            this.reportedCameraCount++;
            RaiseCameraChanged(mapCamera);
        }

        private void RaiseCameraChanged(MapCamera mapCamera)
        {
            if (IsSameCamera(this.currentMapCamera, mapCamera))
            {
                return;
            }

            this.currentMapCamera = mapCamera;
            CameraChanged?.Invoke(this, new MapCameraChangedEventArgs(mapCamera));
        }

        private void ReportOverlayMove(WebMapOverlayMovedEventArgs arguments) =>
            OverlayMoved?.Invoke(this, arguments);

        private ValueTask TapAsync(ScreenPoint screenPoint) =>
        TryCatch(async () =>
        {
            Coordinate coordinate =
                await this.mapOrchestrationService.RetrieveCoordinateByPointAsync(screenPoint);

            MapTapped?.Invoke(this, new MapTappedEventArgs(screenPoint, coordinate));

            SceneFeature sceneFeature =
                await this.mapOrchestrationService.RetrieveFeatureByPointAsync(screenPoint);

            if (sceneFeature is not null)
            {
                FeatureTapped?.Invoke(
                    this,
                    new MapFeatureTappedEventArgs(
                        sceneFeature.LayerId,
                        sceneFeature.FeatureId,
                        sceneFeature.Coordinate));
            }
        });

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
