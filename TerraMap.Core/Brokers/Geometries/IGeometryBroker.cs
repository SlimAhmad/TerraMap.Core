// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Brokers.Geometries
{
    internal interface IGeometryBroker
    {
        ValueTask<double> GetDistanceInMetersAsync(Coordinate startCoordinate, Coordinate endCoordinate);
        ValueTask<double> GetBearingInDegreesAsync(Coordinate startCoordinate, Coordinate endCoordinate);
        ValueTask<bool> ContainsCoordinateAsync(Polygon polygon, Coordinate coordinate);
        ValueTask<double> GetDistanceToPolygonInMetersAsync(Polygon polygon, Coordinate coordinate);
        ValueTask<WorldPoint> ProjectCoordinateAsync(Coordinate coordinate, double zoom, int tileSize);
        ValueTask<Coordinate> UnprojectWorldPointAsync(WorldPoint worldPoint, double zoom, int tileSize);
        ValueTask<double> GetGroundResolutionAsync(double latitude, double zoom, int tileSize);
        ValueTask<TileCoordinate> GetTileCoordinateAsync(Coordinate coordinate, int zoom);
        ValueTask<CoordinateBounds> GetTileBoundsAsync(TileCoordinate tileCoordinate);

        ValueTask<IEnumerable<TileCoordinate>> GetTileCoordinatesAsync(
            CoordinateBounds coordinateBounds,
            int zoom);

        ValueTask<string> EncodePolylineAsync(IEnumerable<Coordinate> coordinates, int precision);
        ValueTask<List<Coordinate>> DecodePolylineAsync(string polyline, int precision);
    }
}
