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

        public ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToCameraChangesAsync(cameraChangeHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTapsAsync(tapHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyElementAsync(
            ElementReference mapElement,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        public ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        public ValueTask RefreshSizeAsync(CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        public ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();

        public ValueTask RemoveMapAsync(CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
