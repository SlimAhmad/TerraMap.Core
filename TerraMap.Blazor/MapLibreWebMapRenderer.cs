// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Services.Orchestrations.Maps;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Draws vector tiles, raster tiles and features in the browser with MapLibre GL JS.
    /// </summary>
    public partial class MapLibreWebMapRenderer : IWebMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;

        /// <summary>
        /// Creates a renderer for one map.
        /// </summary>
        /// <param name="mapLibreWebMapRendererConfiguration">The style and the tile clients to use.</param>
        /// <param name="jsRuntime">The JavaScript runtime that Blazor injects into the page.</param>
        /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
        public MapLibreWebMapRenderer(
            MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration,
            IJSRuntime jsRuntime)
        {
            ArgumentNullException.ThrowIfNull(mapLibreWebMapRendererConfiguration);
            ArgumentNullException.ThrowIfNull(jsRuntime);
            this.serviceProvider = ConfigureDependencies(mapLibreWebMapRendererConfiguration, jsRuntime);

            this.mapOrchestrationService =
                this.serviceProvider.GetRequiredService<IMapOrchestrationService>();
        }

        internal MapLibreWebMapRenderer(IMapOrchestrationService mapOrchestrationService) =>
            this.mapOrchestrationService = mapOrchestrationService;

        /// <inheritdoc />
        public event EventHandler<MapCameraChangedEventArgs> CameraChanged;

        /// <inheritdoc />
        public event EventHandler<MapFeatureTappedEventArgs> FeatureTapped;

        /// <inheritdoc />
        public string Name => "MapLibre GL JS";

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
        public ValueTask AttachAsync(ElementReference mapElement, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyElementAsync(mapElement, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        /// <remarks>
        /// The browser measures the element that shows the map, so the viewport isn't used.
        /// </remarks>
        public ValueTask InitializeAsync(MapState mapState, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                async () =>
                {
                    await this.mapOrchestrationService.ListenToCameraChangesAsync(
                        ReportCamera,
                        cancellationToken);

                    await this.mapOrchestrationService.ListenToTapsAsync(TapAsync, cancellationToken);
                    await this.mapOrchestrationService.AddMapAsync(mapState, cancellationToken);

                    return await this.mapOrchestrationService.RetrieveCameraAsync(cancellationToken);
                },
                cancellationToken);
        }

        /// <inheritdoc />
        /// <remarks>
        /// The map follows the size of its element by itself. Call this method to measure the
        /// element again right away.
        /// </remarks>
        public ValueTask ResizeAsync(MapViewport mapViewport, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RefreshSizeAsync(cancellationToken),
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
    }
}
