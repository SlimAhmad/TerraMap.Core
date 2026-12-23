// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Markers.Geometries
{
    internal static class RoutePath
    {
        internal static double GetLengthInMeters(List<Coordinate> coordinates) =>
            GetSegmentLengths(coordinates).Sum();

        /// <summary>
        /// Gets the point of the route that is nearest to a place. It looks only at the part of the
        /// route between the two distances from its start.
        /// </summary>
        internal static RoutePosition GetPosition(
            List<Coordinate> coordinates,
            Coordinate coordinate,
            double minimumDistance,
            double maximumDistance)
        {
            var nearestPosition = new RoutePosition
            {
                DistanceInMeters = minimumDistance,
                DeviationInMeters = double.PositiveInfinity
            };

            double startDistance = 0;

            for (int index = 0; index < coordinates.Count - 1; index++)
            {
                Coordinate start = coordinates[index];
                Coordinate end = coordinates[index + 1];
                double length = MarkerPath.GetDistanceInMeters(start, end);

                if (startDistance + length >= minimumDistance && startDistance <= maximumDistance && length > 0)
                {
                    // At the end of a segment, rounding can give a little more than 1.
                    double minimumFraction =
                        Math.Clamp((minimumDistance - startDistance) / length, min: 0, max: 1);

                    double maximumFraction =
                        Math.Clamp((maximumDistance - startDistance) / length, minimumFraction, max: 1);

                    double fraction = Math.Clamp(
                        GetNearestFraction(start, end, coordinate),
                        minimumFraction,
                        maximumFraction);

                    double deviation = MarkerPath.GetDistanceInMeters(
                        MarkerPath.GetCoordinate(start, end, fraction),
                        coordinate);

                    if (deviation < nearestPosition.DeviationInMeters)
                    {
                        nearestPosition.DistanceInMeters = startDistance + length * fraction;
                        nearestPosition.DeviationInMeters = deviation;
                    }
                }

                startDistance += length;
            }

            return nearestPosition;
        }

        /// <summary>
        /// Gets the route without its first part. A fraction of 1 leaves only its end, as a line
        /// without length.
        /// </summary>
        internal static List<Coordinate> GetRemainingCoordinates(List<Coordinate> coordinates, double fraction)
        {
            List<double> lengths = GetSegmentLengths(coordinates);
            double hiddenLength = lengths.Sum() * fraction;
            int index = 0;

            while (index < lengths.Count - 1 && hiddenLength > 0 && hiddenLength >= lengths[index])
            {
                hiddenLength -= lengths[index];
                index++;
            }

            double segmentFraction = lengths[index] > 0
                ? Math.Clamp(hiddenLength / lengths[index], min: 0, max: 1)
                : 0;

            Coordinate start = MarkerPath.GetCoordinate(
                coordinates[index],
                coordinates[index + 1],
                segmentFraction);

            return [start, .. coordinates.Skip(index + 1)];
        }

        private static List<double> GetSegmentLengths(List<Coordinate> coordinates)
        {
            return coordinates.Zip(coordinates.Skip(1), MarkerPath.GetDistanceInMeters)
                .ToList();
        }

        /// <summary>
        /// Gets where on the segment the nearest point to a place is. It can be before 0 or after 1.
        /// </summary>
        private static double GetNearestFraction(Coordinate start, Coordinate end, Coordinate coordinate)
        {
            (double segmentX, double segmentY) = MarkerPath.GetDifference(start, end);
            (double x, double y) = MarkerPath.GetDifference(start, coordinate);

            return (x * segmentX + y * segmentY) / (segmentX * segmentX + segmentY * segmentY);
        }
    }
}
