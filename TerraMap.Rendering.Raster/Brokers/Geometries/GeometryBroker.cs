// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Brokers.Geometries
{
    internal class GeometryBroker : IGeometryBroker
    {
        public async ValueTask<ScreenPoint[]> GetScreenPointsAsync(
            MapState mapState,
            IReadOnlyList<Coordinate> coordinates)
        {
            return ScreenProjection.GetScreenPoints(mapState, coordinates);
        }

        public async ValueTask<Coordinate> GetCoordinateAsync(MapState mapState, ScreenPoint screenPoint) =>
            ScreenProjection.GetCoordinate(mapState, screenPoint);

        public async ValueTask<ScreenPoint> GetAnchorAsync(MapState mapState) =>
            ScreenProjection.GetAnchor(mapState);

        public async ValueTask<ScreenPoint[]> GetWorldOffsetsAsync(MapState mapState) =>
            ScreenProjection.GetWorldOffsets(mapState);

        public async ValueTask<List<VisibleTile>> GetVisibleTilesAsync(
            MapState mapState,
            TileCapabilities tileCapabilities)
        {
            return ScreenProjection.GetVisibleTiles(mapState, tileCapabilities);
        }

        public async ValueTask<Coordinate> GetPannedCenterAsync(
            MapState mapState,
            double deltaX,
            double deltaY)
        {
            return ScreenProjection.GetPannedCenter(mapState, deltaX, deltaY);
        }

        public async ValueTask<Coordinate> GetZoomedCenterAsync(
            MapState mapState,
            ScreenPoint screenPoint,
            double zoom)
        {
            return ScreenProjection.GetZoomedCenter(mapState, screenPoint, zoom);
        }

        public async ValueTask<Coordinate> GetTurnedCenterAsync(
            MapState mapState,
            ScreenPoint screenPoint,
            double bearing)
        {
            return ScreenProjection.GetTurnedCenter(mapState, screenPoint, bearing);
        }

        public async ValueTask<double> GetDistanceAsync(ScreenPoint startPoint, ScreenPoint endPoint) =>
            ScreenHitTest.GetDistance(startPoint, endPoint);

        public async ValueTask<double> GetDistanceToLineAsync(
            ScreenPoint screenPoint,
            IReadOnlyList<ScreenPoint> linePoints)
        {
            return ScreenHitTest.GetDistanceToLine(screenPoint, linePoints);
        }

        public async ValueTask<bool> IsInsideRingsAsync(
            ScreenPoint screenPoint,
            IEnumerable<IReadOnlyList<ScreenPoint>> rings)
        {
            return ScreenHitTest.IsInsideRings(screenPoint, rings);
        }
    }
}
