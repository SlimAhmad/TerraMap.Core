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
    }
}
