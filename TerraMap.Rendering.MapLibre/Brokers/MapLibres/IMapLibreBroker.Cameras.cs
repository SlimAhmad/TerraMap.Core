// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask UpdateCameraAsync(MapCamera mapCamera, CameraTransition cameraTransition);
        ValueTask UpdateCameraByPanAsync(double deltaX, double deltaY);
        ValueTask UpdateCameraByZoomAsync(ScreenPoint screenPoint, double zoomDelta);
        ValueTask UpdateCameraByRotationAsync(ScreenPoint screenPoint, double bearingDelta);
        ValueTask<MapCamera> SelectCameraAsync();
        ValueTask<Coordinate> SelectCoordinateAsync(ScreenPoint screenPoint);
        ValueTask<ScreenPoint> SelectScreenPointAsync(Coordinate coordinate);
    }
}
