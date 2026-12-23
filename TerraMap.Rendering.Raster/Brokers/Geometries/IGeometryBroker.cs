// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Brokers.Geometries
{
    internal interface IGeometryBroker
    {
        ValueTask<ScreenPoint[]> GetScreenPointsAsync(MapState mapState, IReadOnlyList<Coordinate> coordinates);
        ValueTask<Coordinate> GetCoordinateAsync(MapState mapState, ScreenPoint screenPoint);
        ValueTask<ScreenPoint> GetAnchorAsync(MapState mapState);
        ValueTask<ScreenPoint[]> GetWorldOffsetsAsync(MapState mapState);
        ValueTask<List<VisibleTile>> GetVisibleTilesAsync(MapState mapState, TileCapabilities tileCapabilities);
        ValueTask<Coordinate> GetPannedCenterAsync(MapState mapState, double deltaX, double deltaY);
        ValueTask<Coordinate> GetZoomedCenterAsync(MapState mapState, ScreenPoint screenPoint, double zoom);
        ValueTask<Coordinate> GetTurnedCenterAsync(MapState mapState, ScreenPoint screenPoint, double bearing);
        ValueTask<double> GetDistanceAsync(ScreenPoint startPoint, ScreenPoint endPoint);
        ValueTask<double> GetDistanceToLineAsync(ScreenPoint screenPoint, IReadOnlyList<ScreenPoint> linePoints);

        ValueTask<bool> IsInsideRingsAsync(
            ScreenPoint screenPoint,
            IEnumerable<IReadOnlyList<ScreenPoint>> rings);
    }
}
