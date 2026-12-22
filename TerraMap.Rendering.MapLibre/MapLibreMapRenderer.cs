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
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps;
using TerraMap.Rendering.Skia;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre
{
    /// <summary>
    /// Draws vector tiles, raster tiles and features with MapLibre.
    /// </summary>
    public partial class MapLibreMapRenderer : ICanvasMapRenderer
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
            throw new System.NotImplementedException();
        }

        internal MapLibreMapRenderer(IMapOrchestrationService mapOrchestrationService) =>
            this.mapOrchestrationService = mapOrchestrationService;

        /// <inheritdoc />
        public event EventHandler<MapCameraChangedEventArgs> CameraChanged;

        /// <inheritdoc />
        public event EventHandler<MapFeatureTappedEventArgs> FeatureTapped;

        /// <inheritdoc />
        public event EventHandler Invalidated;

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
        public ValueTask InitializeAsync(MapState mapState, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask ResizeAsync(MapViewport mapViewport, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask SetCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition = null,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask PanAsync(double deltaX, double deltaY, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask ZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask AddOrUpdateSourceAsync(MapSource mapSource, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask RemoveSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask AddOrUpdateLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask AddOrUpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask DrawAsync(SKCanvas canvas, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask TapAsync(ScreenPoint screenPoint, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask<Coordinate> RetrieveCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        /// <inheritdoc />
        public ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
