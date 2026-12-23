// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Geometries;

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
        ValueTask<double> GetRouteLengthInMetersAsync(List<Coordinate> coordinates);

        ValueTask<RoutePosition> GetRoutePositionAsync(
            List<Coordinate> coordinates,
            Coordinate coordinate,
            double minimumDistance,
            double maximumDistance);

        ValueTask<List<Coordinate>> GetRemainingCoordinatesAsync(List<Coordinate> coordinates, double fraction);
    }
}
