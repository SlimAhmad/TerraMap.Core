// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler);

        ValueTask ListenToCameraChangesAsync(Action<MapCamera> cameraChangeHandler);
        ValueTask ListenToTapsAsync(Func<ScreenPoint, ValueTask> tapHandler);
        ValueTask ListenToGesturesAsync(Action gestureHandler);
        ValueTask ListenToTileFailuresAsync(Action<MapTileFailure> tileFailureHandler);
        ValueTask UpdateElementAsync(ElementReference mapElement);
        ValueTask<bool> SelectIsMapCreatedAsync();

        ValueTask InsertMapAsync(
            MapCamera mapCamera,
            CameraConstraints cameraConstraints,
            MapPadding mapPadding,
            CancellationToken cancellationToken = default);

        ValueTask UpdateSizeAsync(CancellationToken cancellationToken = default);
        ValueTask DeleteMapAsync(CancellationToken cancellationToken = default);
    }
}
