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

namespace TerraMap.Rendering.Raster
{
    /// <summary>
    /// Draws raster tiles and features with SkiaSharp.
    /// </summary>
    public partial class RasterMapRenderer : IRasterMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;
        private readonly int maximumTileRequestCount;
        private readonly SemaphoreSlim changeSemaphore = new SemaphoreSlim(initialCount: 1);
        private readonly SemaphoreSlim drawSemaphore = new SemaphoreSlim(initialCount: 1);

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="rasterMapRendererConfiguration">The tile clients and limits to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="rasterMapRendererConfiguration"/> is null.
        /// </exception>
        public RasterMapRenderer(RasterMapRendererConfiguration rasterMapRendererConfiguration)
        {
            throw new System.NotImplementedException();
        }

        internal RasterMapRenderer(
            IMapOrchestrationService mapOrchestrationService,
            int maximumTileRequestCount)
        {
            this.mapOrchestrationService = mapOrchestrationService;
            this.maximumTileRequestCount = maximumTileRequestCount;
        }

        /// <inheritdoc />
        public event EventHandler<MapCameraChangedEventArgs> CameraChanged;

        /// <inheritdoc />
        public event EventHandler<MapFeatureTappedEventArgs> FeatureTapped;

        /// <inheritdoc />
        public event EventHandler Invalidated;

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

            IsBearingSupported = false,
            IsPitchSupported = false,
            IsClusteringSupported = false,
            IsCameraAnimationSupported = false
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
