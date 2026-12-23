// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Geometries;

namespace TerraMap.Core.Brokers.Geometries
{
    internal class GeometryBroker : IGeometryBroker
    {
        public async ValueTask<double> GetDistanceInMetersAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate)
        {
            return GreatCircle.GetDistanceInMeters(startCoordinate, endCoordinate);
        }

        public async ValueTask<double> GetBearingInDegreesAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate)
        {
            return GreatCircle.GetBearingInDegrees(startCoordinate, endCoordinate);
        }

        public async ValueTask<bool> ContainsCoordinateAsync(Polygon polygon, Coordinate coordinate) =>
            PolygonArea.Contains(polygon, coordinate);

        public async ValueTask<double> GetDistanceToPolygonInMetersAsync(Polygon polygon, Coordinate coordinate) =>
            PolygonArea.GetDistanceInMeters(polygon, coordinate);

        public async ValueTask<WorldPoint> ProjectCoordinateAsync(
            Coordinate coordinate,
            double zoom,
            int tileSize)
        {
            return WebMercator.Project(coordinate, zoom, tileSize);
        }

        public async ValueTask<Coordinate> UnprojectWorldPointAsync(
            WorldPoint worldPoint,
            double zoom,
            int tileSize)
        {
            return WebMercator.Unproject(worldPoint, zoom, tileSize);
        }

        public async ValueTask<double> GetGroundResolutionAsync(double latitude, double zoom, int tileSize) =>
            WebMercator.GetGroundResolution(latitude, zoom, tileSize);

        public async ValueTask<TileCoordinate> GetTileCoordinateAsync(Coordinate coordinate, int zoom) =>
            WebMercator.GetTileCoordinate(coordinate, zoom);

        public async ValueTask<CoordinateBounds> GetTileBoundsAsync(TileCoordinate tileCoordinate) =>
            WebMercator.GetTileBounds(tileCoordinate);

        public async ValueTask<IEnumerable<TileCoordinate>> GetTileCoordinatesAsync(
            CoordinateBounds coordinateBounds,
            int zoom)
        {
            return WebMercator.GetTileCoordinates(coordinateBounds, zoom);
        }

        public async ValueTask<string> EncodePolylineAsync(
            IEnumerable<Coordinate> coordinates,
            int precision)
        {
            return PolylineCodec.Encode(coordinates, precision);
        }

        public async ValueTask<List<Coordinate>> DecodePolylineAsync(string polyline, int precision) =>
            PolylineCodec.Decode(polyline, precision);
    }
}
