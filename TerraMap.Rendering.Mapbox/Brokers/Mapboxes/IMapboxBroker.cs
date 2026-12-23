// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler);

        ValueTask ListenToCameraChangesAsync(Action<MapCamera> cameraChangeHandler);
        ValueTask ListenToTapsAsync(Func<ScreenPoint, ValueTask> tapHandler);
        ValueTask ListenToGesturesAsync(Action gestureHandler);
        ValueTask ListenToTileFailuresAsync(Action<MapTileFailure> tileFailureHandler);
        ValueTask<bool> SelectIsMapCreatedAsync();

        ValueTask InsertMapAsync(
            MapCamera mapCamera,
            CameraConstraints cameraConstraints,
            MapPadding mapPadding,
            CancellationToken cancellationToken = default);

        ValueTask DeleteMapAsync(CancellationToken cancellationToken = default);
    }
}
