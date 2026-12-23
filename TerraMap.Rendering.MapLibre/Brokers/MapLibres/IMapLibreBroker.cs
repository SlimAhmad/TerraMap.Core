// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask ListenToRedrawsAsync(Action redrawHandler);
        ValueTask ListenToTileFailuresAsync(Action<MapTileFailure> tileFailureHandler);

        ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler);

        ValueTask<bool> SelectIsMapCreatedAsync();
        ValueTask InsertMapAsync(MapViewport mapViewport);
        ValueTask UpdateLimitsAsync(CameraConstraints cameraConstraints, MapPadding mapPadding);
        ValueTask UpdateViewportAsync(MapViewport mapViewport);
        ValueTask<SceneImage> SelectFrameAsync(CancellationToken cancellationToken = default);
        ValueTask DeleteMapAsync();
    }
}
