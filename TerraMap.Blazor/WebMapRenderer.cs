// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Services.Orchestrations.Maps;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Draws vector tiles, raster tiles and features in the browser. The derived class chooses the
    /// JavaScript library that draws the map.
    /// </summary>
    public abstract partial class WebMapRenderer : IWebMapRenderer, IStyledMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;

        internal WebMapRenderer(
            WebMapConfiguration webMapConfiguration,
            ILoggerFactory loggerFactory,
            IJSRuntime jsRuntime)
        {
            ArgumentNullException.ThrowIfNull(jsRuntime);
            this.serviceProvider = ConfigureDependencies(webMapConfiguration, loggerFactory, jsRuntime);
            MapStyles = webMapConfiguration.MapStyles ?? new List<MapStyle>();

            this.mapOrchestrationService =
                this.serviceProvider.GetRequiredService<IMapOrchestrationService>();
        }

        internal WebMapRenderer(IMapOrchestrationService mapOrchestrationService) =>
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
        public event EventHandler<WebMapOverlayMovedEventArgs> OverlayMoved;

        /// <inheritdoc />
        public abstract string Name { get; }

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
                    await this.mapOrchestrationService.ListenToGesturesAsync(ReportGesture, cancellationToken);
                    await this.mapOrchestrationService.ListenToTileFailuresAsync(ReportTileFailure, cancellationToken);

                    await this.mapOrchestrationService.ListenToOverlayMovesAsync(
                        ReportOverlayMove,
                        cancellationToken);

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
        public ValueTask MoveFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyFeaturesAsync(
                    mapSourceId,
                    mapFeatures,
                    featureTransition,
                    cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask RemoveFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                    mapSourceId,
                    mapFeatureIds,
                    cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask TrimLineAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.TrimLineAsync(
                    mapSourceId,
                    mapFeatureId,
                    fraction,
                    duration,
                    cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask FollowFeatureAsync(
            string mapSourceId,
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.FollowFeatureAsync(
                    mapSourceId,
                    mapFeatureId,
                    featureCamera,
                    cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.StopFollowingAsync(cancellationToken),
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
        public ValueTask AddOrUpdateOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.AddOrModifyOverlayAsync(webMapOverlay, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask RemoveOverlayByIdAsync(
            string webMapOverlayId,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RemoveOverlayByIdAsync(webMapOverlayId, cancellationToken),
                cancellationToken);
        }
    }
}
