// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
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

        public async ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default)
        {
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
    }
}
