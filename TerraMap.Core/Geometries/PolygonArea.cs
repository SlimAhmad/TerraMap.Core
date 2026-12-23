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

        internal static double GetDistanceInMeters(Polygon polygon, Coordinate coordinate) =>
            throw new NotImplementedException();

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
