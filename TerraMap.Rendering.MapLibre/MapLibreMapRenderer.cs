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
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using TerraMap.Rendering.Skia;

namespace TerraMap.Rendering.MapLibre
{
    /// <summary>
    /// Draws vector tiles, raster tiles and features with MapLibre.
    /// </summary>
    public partial class MapLibreMapRenderer : ICanvasMapRenderer, IStyledMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="mapLibreMapRendererConfiguration">The style and the tile clients to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapLibreMapRendererConfiguration"/> is null.
        /// </exception>
        public MapLibreMapRenderer(MapLibreMapRendererConfiguration mapLibreMapRendererConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapLibreMapRendererConfiguration);
            this.serviceProvider = ConfigureDependencies(mapLibreMapRendererConfiguration);
            MapStyles = mapLibreMapRendererConfiguration.MapStyles ?? new List<MapStyle>();

            this.mapOrchestrationService =
                this.serviceProvider.GetRequiredService<IMapOrchestrationService>();
        }

        internal MapLibreMapRenderer(IMapOrchestrationService mapOrchestrationService) =>
            this.mapOrchestrationService = mapOrchestrationService;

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
        public string Name => "MapLibre";

        /// <inheritdoc />
        public RendererCapabilities Capabilities => new RendererCapabilities
        {
            SourceTypes = [MapSourceType.RasterTiles, MapSourceType.VectorTiles, MapSourceType.Features],

            LayerTypes =
            [
                MapLayerType.Raster,
                MapLayerType.Fill,
                MapLayerType.Line,
                MapLayerType.Circle,
                MapLayerType.Symbol
            ],

            IsBearingSupported = true,
            IsPitchSupported = true,
            IsClusteringSupported = true,
            IsCameraAnimationSupported = true
        };

        /// <inheritdoc />
        public async ValueTask InitializeAsync(MapState mapState, CancellationToken cancellationToken = default)
        {
            await ChangeAsync(
                async () =>
                {
                    await this.mapOrchestrationService.ListenToRedrawsAsync(RequestFrame, cancellationToken);
                    await this.mapOrchestrationService.ListenToTileFailuresAsync(ReportTileFailure, cancellationToken);
                    await this.mapOrchestrationService.AddMapAsync(mapState, cancellationToken);

                    return await this.mapOrchestrationService.RetrieveCameraAsync(cancellationToken);
                },
                cancellationToken);

            StartFrameLoader();
        }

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
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyCameraAsync(mapCamera, cameraTransition, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask PanAsync(double deltaX, double deltaY, CancellationToken cancellationToken = default)
        {
            MapGestured?.Invoke(this, EventArgs.Empty);

            return ChangeAsync(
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

            return ChangeAsync(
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

            return ChangeAsync(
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
            TryCatch(() => this.mapOrchestrationService.DrawMapAsync(canvas, cancellationToken));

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
