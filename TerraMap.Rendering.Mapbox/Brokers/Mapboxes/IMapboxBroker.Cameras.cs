// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask UpdateCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default);

        ValueTask<MapCamera> SelectCameraAsync(CancellationToken cancellationToken = default);

        ValueTask<Coordinate> SelectCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask<ScreenPoint> SelectScreenPointAsync(
            Coordinate coordinate,
            CancellationToken cancellationToken = default);
    }
}
