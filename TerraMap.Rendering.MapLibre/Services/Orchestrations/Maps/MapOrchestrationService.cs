// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles;
using TerraMap.Rendering.MapLibre.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService : IMapOrchestrationService
    {
        private readonly ISceneService sceneService;
        private readonly IMapTileService mapTileService;
        private readonly ISurfaceService surfaceService;
        private readonly ILoggingBroker loggingBroker;

        public MapOrchestrationService(
            ISceneService sceneService,
            IMapTileService mapTileService,
            ISurfaceService surfaceService,
            ILoggingBroker loggingBroker)
        {
            this.sceneService = sceneService;
            this.mapTileService = mapTileService;
            this.surfaceService = surfaceService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToRedrawsAsync(
            Action redrawHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToRedrawsAsync(redrawHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTileFailuresAsync(tileFailureHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTileRequestsAsync(RetrieveSceneTileAsync, cancellationToken);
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

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveCameraAsync(cancellationToken);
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

            SceneImage sceneImage =
                await this.surfaceService.RetrieveSceneImageAsync(mapImage, cancellationToken);

            await this.sceneService.AddOrModifyImageAsync(sceneImage, cancellationToken);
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

            return await this.sceneService.RetrieveAttributionsAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask LoadFrameAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            SceneImage frame = await this.sceneService.RetrieveFrameAsync(cancellationToken);
            await this.surfaceService.ModifyFrameAsync(frame, cancellationToken);
        },
        cancellationToken);

        public ValueTask DrawMapAsync(SKCanvas canvas, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.surfaceService.DrawFrameAsync(canvas, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveMapAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveStateAsync(cancellationToken);
        },
        cancellationToken);

        private async ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            MapSource mapSource,
            CancellationToken cancellationToken)
        {
            return mapSource?.Type is MapSourceType.RasterTiles or MapSourceType.VectorTiles
                ? await this.mapTileService.RetrieveTileCapabilitiesAsync(mapSource.Id, cancellationToken)
                : null;
        }

        private async ValueTask<SceneTileResponse> RetrieveSceneTileAsync(
            SceneTileRequest sceneTileRequest,
            CancellationToken cancellationToken)
        {
            try
            {
                Tile tile = await this.mapTileService.RetrieveTileAsync(
                    sceneTileRequest.SourceId,
                    sceneTileRequest.TileCoordinate,
                    cancellationToken);

                return new SceneTileResponse
                {
                    IsSuccessful = true,
                    Content = tile.Content
                };
            }
            catch (MapTileDependencyValidationException mapTileDependencyValidationException)
                when (mapTileDependencyValidationException.InnerException is NotFoundTileException)
            {
                // A server without a tile at this address isn't an error, for example out at sea.
                var emptySceneTileResponse = new SceneTileResponse();
                emptySceneTileResponse.IsSuccessful = true;

                return emptySceneTileResponse;
            }
            catch (Exception)
            {
                // The service has logged the failure. MapLibre asks again for a tile that failed.
                return new SceneTileResponse();
            }
        }
    }
}
