// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Navigation.Models.Brokers.Geometries;

namespace TerraMap.Navigation.Geometries
{
    internal static class RouteLine
    {
        private const double EarthRadiusInMeters = 6371008.8;
        private const double DegreesToRadians = Math.PI / 180;

        internal static double GetLengthInMeters(IReadOnlyList<Coordinate> coordinates)
        {
            double lengthInMeters = 0;

            for (int index = 1; index < coordinates.Count; index++)
            {
                (double x, double y) = GetOffsetInMeters(coordinates[index - 1], coordinates[index]);
                lengthInMeters += Math.Sqrt(x * x + y * y);
            }

            return lengthInMeters;
        }

        // Looks only at the part of the route between the two distances, so that a route that
        // crosses or repeats itself doesn't make the traveller jump ahead.
        internal static RoutePosition GetPosition(
            IReadOnlyList<Coordinate> coordinates,
            Coordinate coordinate,
            double minimumDistanceInMeters,
            double maximumDistanceInMeters)
        {
            RoutePosition nearestPosition = null;
            double segmentStartInMeters = 0;

            for (int index = 1; index < coordinates.Count; index++)
            {
                Coordinate startCoordinate = coordinates[index - 1];
                Coordinate endCoordinate = coordinates[index];
                (double endX, double endY) = GetOffsetInMeters(startCoordinate, endCoordinate);
                double segmentLengthInMeters = Math.Sqrt(endX * endX + endY * endY);
                double segmentEndInMeters = segmentStartInMeters + segmentLengthInMeters;

                if (segmentLengthInMeters > 0
                    && segmentEndInMeters >= minimumDistanceInMeters
                    && segmentStartInMeters <= maximumDistanceInMeters)
                {
                    (double x, double y) = GetOffsetInMeters(startCoordinate, coordinate);

                    double fraction = Math.Clamp(
                        (x * endX + y * endY) / (segmentLengthInMeters * segmentLengthInMeters),
                        min: 0,
                        max: 1);

                    double offsetX = x - fraction * endX;
                    double offsetY = y - fraction * endY;
                    double distanceFromRouteInMeters = Math.Sqrt(offsetX * offsetX + offsetY * offsetY);

                    if (nearestPosition is null
                        || distanceFromRouteInMeters < nearestPosition.DistanceFromRouteInMeters)
                    {
                        nearestPosition = new RoutePosition
                        {
                            Coordinate = Interpolate(startCoordinate, endCoordinate, fraction),
                            DistanceFromStartInMeters = segmentStartInMeters + fraction * segmentLengthInMeters,
                            DistanceFromRouteInMeters = distanceFromRouteInMeters
                        };
                    }
                }

                segmentStartInMeters = segmentEndInMeters;
            }

            return nearestPosition;
        }

        // The distances here are short, so a flat map around the start is accurate enough.
        private static (double X, double Y) GetOffsetInMeters(
            Coordinate startCoordinate,
            Coordinate endCoordinate)
        {
            double latitude = (startCoordinate.Latitude + endCoordinate.Latitude) / 2 * DegreesToRadians;
            double longitudeDifference = GetLongitudeDifference(startCoordinate, endCoordinate);

            double x = longitudeDifference * DegreesToRadians * Math.Cos(latitude) * EarthRadiusInMeters;

            double y =
                (endCoordinate.Latitude - startCoordinate.Latitude) * DegreesToRadians * EarthRadiusInMeters;

            return (x, y);
        }

        private static double GetLongitudeDifference(Coordinate startCoordinate, Coordinate endCoordinate) =>
            Math.IEEERemainder(endCoordinate.Longitude - startCoordinate.Longitude, 360);

        private static Coordinate Interpolate(
            Coordinate startCoordinate,
            Coordinate endCoordinate,
            double fraction)
        {
            double longitudeDifference = GetLongitudeDifference(startCoordinate, endCoordinate);

            return new Coordinate
            {
                Latitude = startCoordinate.Latitude
                    + fraction * (endCoordinate.Latitude - startCoordinate.Latitude),

                Longitude = Math.IEEERemainder(
                    startCoordinate.Longitude + fraction * longitudeDifference,
                    360)
            };
        }
    }
}
