// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Services.Foundations.MapTiles;
using TerraMap.Blazor.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService : IMapOrchestrationService
    {
        private readonly ISceneService sceneService;
        private readonly IMapTileService mapTileService;
        private readonly ILoggingBroker loggingBroker;

        public MapOrchestrationService(
            ISceneService sceneService,
            IMapTileService mapTileService,
            ILoggingBroker loggingBroker)
        {
            this.sceneService = sceneService;
            this.mapTileService = mapTileService;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default)
        {
            await this.sceneService.ListenToCameraChangesAsync(cameraChangeHandler, cancellationToken);
        }

        public async ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default)
        {
            await this.sceneService.ListenToTapsAsync(tapHandler, cancellationToken);
        }
    }
}
