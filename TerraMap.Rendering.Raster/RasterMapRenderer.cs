// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Services.Orchestrations.Maps;
using TerraMap.Rendering.Skia;

namespace TerraMap.Rendering.Raster
{
    /// <summary>
    /// Draws raster tiles and features with SkiaSharp.
    /// </summary>
    public partial class RasterMapRenderer : ICanvasMapRenderer, IStyledMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;
        private readonly int maximumTileRequestCount;
        private readonly TimeSpan tileRetryDelay;
        private readonly SemaphoreSlim changeSemaphore = new SemaphoreSlim(initialCount: 1);
        private readonly SemaphoreSlim drawSemaphore = new SemaphoreSlim(initialCount: 1);

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="canvasMapRendererConfiguration">The tile clients and limits to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="canvasMapRendererConfiguration"/> is null.
        /// </exception>
        public RasterMapRenderer(RasterMapRendererConfiguration canvasMapRendererConfiguration)
        {
            ArgumentNullException.ThrowIfNull(canvasMapRendererConfiguration);
            this.serviceProvider = ConfigureDependencies(canvasMapRendererConfiguration);
            MapStyles = canvasMapRendererConfiguration.MapStyles ?? new List<MapStyle>();
            this.maximumTileRequestCount = canvasMapRendererConfiguration.MaximumTileRequestCount;
            this.tileRetryDelay = canvasMapRendererConfiguration.TileRetryDelay;

            this.mapOrchestrationService =
                this.serviceProvider.GetRequiredService<IMapOrchestrationService>();
        }

        internal RasterMapRenderer(
            IMapOrchestrationService mapOrchestrationService,
            int maximumTileRequestCount,
            TimeSpan tileRetryDelay)
        {
            this.mapOrchestrationService = mapOrchestrationService;
            this.maximumTileRequestCount = maximumTileRequestCount;
            this.tileRetryDelay = tileRetryDelay;
        }

        /// <inheritdoc />
        public event EventHandler<MapCameraChangedEventArgs> CameraChanged;

        /// <inheritdoc />
        public event EventHandler<MapFeatureTappedEventArgs> FeatureTapped;

        /// <inheritdoc />
        public event EventHandler<MapTappedEventArgs> MapTapped;

        /// <inheritdoc />
        public event EventHandler MapGestured;

        /// <inheritdoc />
        public event EventHandler<MapTileFailedEventArgs> TileFailed;

        /// <inheritdoc />
        public event EventHandler Invalidated;

        /// <inheritdoc />
        public event EventHandler PlacesMoved;

        /// <inheritdoc />
        public string Name => "Raster";

        /// <inheritdoc />
        public RendererCapabilities Capabilities => new RendererCapabilities
        {
            SourceTypes = [MapSourceType.RasterTiles, MapSourceType.Features],

            LayerTypes =
            [
                MapLayerType.Raster,
                MapLayerType.Fill,
                MapLayerType.Line,
                MapLayerType.Circle,
                MapLayerType.Symbol
            ],

            IsBearingSupported = true,
            IsPitchSupported = false,
            IsClusteringSupported = false,
            IsCameraAnimationSupported = false
        };

        /// <inheritdoc />
        public ValueTask InitializeAsync(MapState mapState, CancellationToken cancellationToken = default) =>
            ChangeAsync(() => this.mapOrchestrationService.AddMapAsync(mapState, cancellationToken), cancellationToken);

        /// <inheritdoc />
        public ValueTask ResizeAsync(MapViewport mapViewport, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyViewportAsync(mapViewport, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask SetCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition = null,
            CancellationToken cancellationToken = default)
        {
            return ChangeCameraAsync(
                () => this.mapOrchestrationService.ModifyCameraAsync(mapCamera, cameraTransition, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask PanAsync(double deltaX, double deltaY, CancellationToken cancellationToken = default)
        {
            MapGestured?.Invoke(this, EventArgs.Empty);

            return ChangeCameraAsync(
                () => this.mapOrchestrationService.ModifyCameraByPanAsync(deltaX, deltaY, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask ZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default)
        {
            MapGestured?.Invoke(this, EventArgs.Empty);

            return ChangeCameraAsync(
                () => this.mapOrchestrationService.ModifyCameraByZoomAsync(screenPoint, zoomDelta, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask RotateAsync(
            ScreenPoint screenPoint,
            double bearingDelta,
            CancellationToken cancellationToken = default)
        {
            MapGestured?.Invoke(this, EventArgs.Empty);

            return ChangeCameraAsync(
                () => this.mapOrchestrationService.ModifyCameraByRotationAsync(
                    screenPoint,
                    bearingDelta,
                    cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask AddOrUpdateSourceAsync(MapSource mapSource, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.AddOrModifySourceAsync(mapSource, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask RemoveSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RemoveSourceByIdAsync(mapSourceId, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask AddOrUpdateLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.AddOrModifyLayerAsync(mapLayer, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RemoveLayerByIdAsync(mapLayerId, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask AddOrUpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.AddOrModifyImageAsync(mapImage, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask DrawAsync(SKCanvas canvas, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            await this.drawSemaphore.WaitAsync(cancellationToken);

            try
            {
                await this.mapOrchestrationService.DrawMapAsync(canvas, cancellationToken);
            }
            finally
            {
                this.drawSemaphore.Release();
            }
        });

        /// <inheritdoc />
        public ValueTask TapAsync(ScreenPoint screenPoint, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            Coordinate coordinate =
                await this.mapOrchestrationService.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken);

            MapTapped?.Invoke(this, new MapTappedEventArgs(screenPoint, coordinate));

            SceneFeature sceneFeature =
                await this.mapOrchestrationService.RetrieveFeatureByPointAsync(screenPoint, cancellationToken);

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

        /// <inheritdoc />
        public ValueTask<ScreenPoint?> RetrieveScreenPointAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapOrchestrationService.RetrieveScreenPointByAnchorAsync(mapAnchor, cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<Coordinate> RetrieveCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.mapOrchestrationService.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default) =>
            TryCatch(() => this.mapOrchestrationService.RetrieveAttributionsAsync(cancellationToken));
    }
}
