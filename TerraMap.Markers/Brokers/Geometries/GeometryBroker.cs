// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Geometries;

namespace TerraMap.Markers.Brokers.Geometries
{
    internal class GeometryBroker : IGeometryBroker
    {
        public async ValueTask<double> GetDistanceInMetersAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate) =>
            MarkerPath.GetDistanceInMeters(startCoordinate, endCoordinate);

        public async ValueTask<double> GetBearingAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate) =>
            MarkerPath.GetBearing(startCoordinate, endCoordinate);

        public async ValueTask<Coordinate> GetCoordinateAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate,
            double fraction) =>
            MarkerPath.GetCoordinate(startCoordinate, endCoordinate, fraction);

        public async ValueTask<double> GetRotationAsync(double startRotation, double endRotation, double fraction) =>
            MarkerPath.GetRotation(startRotation, endRotation, fraction);
    }
}
