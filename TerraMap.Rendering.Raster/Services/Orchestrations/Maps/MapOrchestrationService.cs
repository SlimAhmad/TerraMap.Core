// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Services.Foundations.RasterTiles;
using TerraMap.Rendering.Raster.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService : IMapOrchestrationService
    {
        private readonly ISceneService sceneService;
        private readonly IRasterTileService rasterTileService;
        private readonly ISurfaceService surfaceService;
        private readonly ILoggingBroker loggingBroker;

        public MapOrchestrationService(
            ISceneService sceneService,
            IRasterTileService rasterTileService,
            ISurfaceService surfaceService,
            ILoggingBroker loggingBroker)
        {
            this.sceneService = sceneService;
            this.rasterTileService = rasterTileService;
            this.surfaceService = surfaceService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.AddStateAsync(mapState, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyViewportAsync(
            MapViewport mapViewport,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ModifyViewportAsync(mapViewport, cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.ModifyCameraAsync(mapCamera, cameraTransition, cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByPanAsync(
            double deltaX,
            double deltaY,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.ModifyCameraByPanAsync(deltaX, deltaY, cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.ModifyCameraByZoomAsync(screenPoint, zoomDelta, cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByRotationAsync(
            ScreenPoint screenPoint,
            double bearingDelta,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.ModifyCameraByRotationAsync(screenPoint, bearingDelta, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifySourceAsync(
            MapSource mapSource,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var sceneSource = new SceneSource
            {
                Source = mapSource,
                TileCapabilities = await RetrieveTileCapabilitiesAsync(mapSource, cancellationToken)
            };

            await this.sceneService.AddOrModifySourceAsync(sceneSource, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveSourceByIdAsync(mapSourceId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.AddOrModifyLayerAsync(mapLayer, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveLayerByIdAsync(mapLayerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.surfaceService.AddOrModifyImageAsync(mapImage, cancellationToken);
        },
        cancellationToken);

        public ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken);
        },
        cancellationToken);

        public ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveScreenPointByAnchorAsync(mapAnchor, cancellationToken);
        },
        cancellationToken);

        public ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveFeatureByPointAsync(screenPoint, cancellationToken);
        },
        cancellationToken);

        public ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Scene scene = await this.sceneService.RetrieveSceneAsync(cancellationToken);

            return scene.Layers.Select(layer => GetAttribution(scene.Sources[layer.SourceId]))
                .Where(attribution => !string.IsNullOrWhiteSpace(attribution))
                    .Distinct()
                        .ToList();
        },
        cancellationToken);

        public ValueTask<bool> LoadNextTileAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Scene scene = await this.sceneService.RetrieveSceneAsync(cancellationToken);
            TileImage tileImage = await this.surfaceService.AddNextTileImageAsync(scene, cancellationToken);

            if (tileImage is null)
            {
                return false;
            }

            await LoadTileImageAsync(tileImage, tileFailureHandler, cancellationToken);

            return true;
        },
        cancellationToken);

        public ValueTask DrawMapAsync(SKCanvas canvas, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Scene scene = await this.sceneService.RetrieveSceneAsync(cancellationToken);
            await this.surfaceService.DrawSceneAsync(canvas, scene, cancellationToken);
        },
        cancellationToken);

        private async ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            MapSource mapSource,
            CancellationToken cancellationToken)
        {
            return mapSource?.Type is MapSourceType.RasterTiles
                ? await this.rasterTileService.RetrieveTileCapabilitiesAsync(mapSource.Id, cancellationToken)
                : null;
        }

        private static string GetAttribution(SceneSource sceneSource) =>
            sceneSource.Source.Attribution ?? sceneSource.TileCapabilities?.Attribution;

        private async ValueTask LoadTileImageAsync(
            TileImage tileImage,
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken)
        {
            try
            {
                Tile tile = await this.rasterTileService.RetrieveTileAsync(
                    tileImage.Key.SourceId,
                    tileImage.GetTileCoordinate(),
                    cancellationToken);

                await this.surfaceService.ModifyTileImageAsync(tileImage, tile, cancellationToken);
            }
            catch (Exception exception)
                when (exception is RasterTileValidationException
                    or RasterTileDependencyValidationException
                    or RasterTileDependencyException
                    or RasterTileServiceException
                    or SurfaceValidationException
                    or SurfaceServiceException)
            {
                await this.surfaceService.ModifyTileImageAsFailedAsync(tileImage, cancellationToken);

                // A server without a tile at this address isn't an error, for example out at sea.
                if (exception.InnerException is not NotFoundTileException)
                {
                    tileFailureHandler(CreateMapTileFailure(tileImage.Key.SourceId, exception));
                }
            }
        }

        private static MapTileFailure CreateMapTileFailure(string sourceId, Exception exception)
        {
            Exception innermostException = exception.GetBaseException();

            return new MapTileFailure
            {
                SourceId = sourceId,
                StatusCode = (int?)(innermostException as HttpRequestException)?.StatusCode
            };
        }
    }
}
