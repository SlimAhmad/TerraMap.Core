// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Core.Geometries
{
    internal static class PolygonArea
    {
        private const double FullCircle = 360;

        // Treats degrees as a flat plane, so edges are straight on a Mercator-style map and
        // not great circles. An edge always takes the shorter way around the world, so an edge
        // wider than 180 degrees needs extra points. Rings around a pole aren't supported.
        internal static bool Contains(Polygon polygon, Coordinate coordinate)
        {
            IEnumerable<List<Coordinate>> holes = polygon.Holes ?? [];

            return IsInsideRing(polygon.OuterRing, coordinate)
                && holes.All(hole => !IsInsideRing(hole, coordinate));
        }

        // Returns 0 for a coordinate in the polygon. The nearest point of an edge is searched on a flat
        // plane around the coordinate, which is exact enough for the edges near it.
        internal static double GetDistanceInMeters(Polygon polygon, Coordinate coordinate)
        {
            if (Contains(polygon, coordinate))
            {
                return 0;
            }

            IEnumerable<List<Coordinate>> rings = [polygon.OuterRing, .. polygon.Holes ?? []];

            return rings.SelectMany(ring => ring.Select((end, index) =>
                GetDistanceToEdgeInMeters(start: ring[index == 0 ? ^1 : index - 1], end, coordinate)))
                    .Min();
        }

        private static double GetDistanceToEdgeInMeters(Coordinate start, Coordinate end, Coordinate coordinate)
        {
            double longitudeScale = Math.Cos(double.DegreesToRadians(coordinate.Latitude));
            double edgeLongitude = GetShortestLongitudeDifference(start.Longitude, end.Longitude);
            double edgeX = edgeLongitude * longitudeScale;
            double edgeY = end.Latitude - start.Latitude;

            double middleLongitudeDifference = GetShortestLongitudeDifference(
                coordinate.Longitude,
                start.Longitude + edgeLongitude / 2);

            double startX = (middleLongitudeDifference - edgeLongitude / 2) * longitudeScale;
            double startY = start.Latitude - coordinate.Latitude;
            double squaredEdgeLength = edgeX * edgeX + edgeY * edgeY;

            double edgeFraction = squaredEdgeLength == 0
                ? 0
                : Math.Clamp(-(startX * edgeX + startY * edgeY) / squaredEdgeLength, min: 0, max: 1);

            var nearestCoordinate = new Coordinate
            {
                Latitude = start.Latitude + edgeFraction * edgeY,
                Longitude = start.Longitude + edgeFraction * edgeLongitude
            };

            return GreatCircle.GetDistanceInMeters(coordinate, nearestCoordinate);
        }

        private static double GetShortestLongitudeDifference(double startLongitude, double endLongitude)
        {
            double difference = endLongitude - startLongitude;

            return difference - Math.Round(difference / FullCircle) * FullCircle;
        }

        private static bool IsInsideRing(List<Coordinate> ring, Coordinate coordinate)
        {
            double[] longitudes = UnwrapLongitudes(ring);

            if (longitudes.Length == 0)
            {
                return false;
            }

            double westernLongitude = longitudes.Min();

            double alignedLongitude = coordinate.Longitude
                - Math.Floor((coordinate.Longitude - westernLongitude) / FullCircle) * FullCircle;

            bool isInside = false;

            for (int current = 0, previous = ring.Count - 1; current < ring.Count; previous = current++)
            {
                bool isEdgeCrossingLatitude =
                    ring[current].Latitude > coordinate.Latitude != ring[previous].Latitude > coordinate.Latitude;

                if (isEdgeCrossingLatitude)
                {
                    double edgeFraction = (coordinate.Latitude - ring[current].Latitude)
                        / (ring[previous].Latitude - ring[current].Latitude);

                    double crossingLongitude = longitudes[current]
                        + edgeFraction * (longitudes[previous] - longitudes[current]);

                    isInside ^= alignedLongitude < crossingLongitude;
                }
            }

            return isInside;
        }

        // Makes each longitude continue from the one before it, so that a ring across the
        // 180th meridian doesn't jump by 360 degrees.
        private static double[] UnwrapLongitudes(List<Coordinate> ring)
        {
            double[] longitudes = ring.Select(coordinate => coordinate.Longitude).ToArray();

            for (int index = 1; index < longitudes.Length; index++)
            {
                double difference = longitudes[index] - longitudes[index - 1];
                longitudes[index] -= Math.Round(difference / FullCircle) * FullCircle;
            }

            return longitudes;
        }
    }
}
