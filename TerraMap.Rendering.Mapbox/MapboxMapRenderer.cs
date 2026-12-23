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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Renderers;
using TerraMap.Rendering.Mapbox.Services.Orchestrations.Maps;

namespace TerraMap.Rendering.Mapbox
{
    /// <summary>
    /// Draws Mapbox styles, vector tiles, raster tiles and features with Mapbox's native SDK. Each
    /// platform has its own derived class.
    /// </summary>
    /// <remarks>
    /// You need a Mapbox account, and Mapbox bills it for the use of the map. Don't hide the Mapbox logo
    /// or the credits on the map.
    /// </remarks>
    public abstract partial class MapboxMapRenderer : IOverlayMapRenderer, IAdjustableMapRenderer
    {
        private readonly ServiceProvider serviceProvider;
        private readonly IMapOrchestrationService mapOrchestrationService;

        internal MapboxMapRenderer(
            MapboxMapRendererConfiguration mapboxMapRendererConfiguration,
            IMapboxBroker mapboxBroker)
        {
            ValidateConfiguration(mapboxMapRendererConfiguration);

            this.serviceProvider = ConfigureDependencies(
                CreateMapboxConfiguration(mapboxMapRendererConfiguration),
                mapboxMapRendererConfiguration.LoggerFactory,
                mapboxBroker);
            MapStyles = mapboxMapRendererConfiguration.MapStyles ?? new List<MapStyle>();

            this.mapOrchestrationService =
                this.serviceProvider.GetRequiredService<IMapOrchestrationService>();
        }

        internal MapboxMapRenderer(IMapOrchestrationService mapOrchestrationService) =>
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
        public event EventHandler PlacesMoved;

        /// <inheritdoc />
        public string Name => "Mapbox";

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
        /// <remarks>
        /// The native view measures itself, so the viewport isn't used.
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
                    await this.mapOrchestrationService.AddMapAsync(mapState, cancellationToken);

                    return await this.mapOrchestrationService.RetrieveCameraAsync(cancellationToken);
                },
                cancellationToken);
        }

        /// <inheritdoc />
        /// <remarks>
        /// The native view measures itself, so the viewport isn't used.
        /// </remarks>
        public ValueTask ResizeAsync(MapViewport mapViewport, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.RetrieveCameraAsync(cancellationToken),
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
    }
}
