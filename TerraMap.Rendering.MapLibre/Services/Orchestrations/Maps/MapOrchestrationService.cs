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
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles;
using TerraMap.Rendering.MapLibre.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces;
using TerraMap.Rendering.Skia.Models.Renderers;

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

        public async ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default)
        {
            await this.sceneService.ListenToTileRequestsAsync(RetrieveSceneTileAsync, cancellationToken);
            await this.sceneService.AddStateAsync(mapState, cancellationToken);
        }

        public async ValueTask ModifyViewportAsync(
            MapViewport mapViewport,
            CancellationToken cancellationToken = default)
        {
            await this.sceneService.ModifyViewportAsync(mapViewport, cancellationToken);
        }

        public async ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default)
        {
            return await this.sceneService.ModifyCameraAsync(mapCamera, cameraTransition, cancellationToken);
        }

        public async ValueTask<MapCamera> ModifyCameraByPanAsync(
            double deltaX,
            double deltaY,
            CancellationToken cancellationToken = default)
        {
            return await this.sceneService.ModifyCameraByPanAsync(deltaX, deltaY, cancellationToken);
        }

        public async ValueTask<MapCamera> ModifyCameraByZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default)
        {
            return await this.sceneService.ModifyCameraByZoomAsync(screenPoint, zoomDelta, cancellationToken);
        }

        public async ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default)
        {
            return await this.sceneService.RetrieveCameraAsync(cancellationToken);
        }

        public async ValueTask RemoveMapAsync(CancellationToken cancellationToken = default)
        {
            await this.sceneService.RemoveStateAsync(cancellationToken);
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
            catch (Exception)
            {
                // The service has logged the failure. MapLibre asks again for a tile that failed.
                return new SceneTileResponse();
            }
        }
    }
}
