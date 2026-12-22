// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double DefaultMaximumZoom = 22;
        private const double DefaultMaximumPitch = 60;
        private const double MaximumPitch = 85;
        private readonly IMapLibreBroker mapLibreBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(IMapLibreBroker mapLibreBroker, ILoggingBroker loggingBroker)
        {
            this.mapLibreBroker = mapLibreBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToRedrawsAsync(
            Action redrawHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(redrawHandler, name: "Redraw handler");
            await this.mapLibreBroker.ListenToRedrawsAsync(redrawHandler);
        },
        cancellationToken);

        public ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileRequestHandler, name: "Tile request handler");
            await this.mapLibreBroker.ListenToTileRequestsAsync(tileRequestHandler);
        },
        cancellationToken);

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
