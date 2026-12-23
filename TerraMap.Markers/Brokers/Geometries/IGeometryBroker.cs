// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Markers.Brokers.Geometries
{
    internal interface IGeometryBroker
    {
        ValueTask<double> GetDistanceInMetersAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate);

        ValueTask<double> GetBearingAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate);

        ValueTask<Coordinate> GetCoordinateAsync(
            Coordinate startCoordinate,
            Coordinate endCoordinate,
            double fraction);

        ValueTask<double> GetRotationAsync(double startRotation, double endRotation, double fraction);
    }
}
