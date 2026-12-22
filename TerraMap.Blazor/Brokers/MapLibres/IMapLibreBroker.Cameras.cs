// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask UpdateCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default);

        ValueTask<MapCamera> SelectCameraAsync(CancellationToken cancellationToken = default);

        ValueTask<Coordinate> SelectCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);
    }
}
