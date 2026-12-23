// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    // Mapbox's phone SDKs leave out the points of a trace that match no road, without saying which.
    // The matched points keep their order, so this finds the closest fit that keeps it too.
    internal static class MapboxTracepointAligner
    {
        internal static List<MapboxTracepoint> AlignTracepoints(
            string coordinates,
            List<MapboxTracepoint> matchedTracepoints)
        {
            List<double[]> positions = coordinates.Split(';').Select(ReadPosition).ToList();
            var alignedTracepoints = new List<MapboxTracepoint>(new MapboxTracepoint[positions.Count]);
            double[,] totals = CalculateTotals(positions, matchedTracepoints);
            int matchedCount = matchedTracepoints.Count;

            for (int positionCount = positions.Count; matchedCount > 0; positionCount--)
            {
                if (positionCount == matchedCount
                    || totals[matchedCount, positionCount] < totals[matchedCount, positionCount - 1])
                {
                    alignedTracepoints[positionCount - 1] = matchedTracepoints[matchedCount - 1];
                    matchedCount--;
                }
            }

            return alignedTracepoints;
        }

        // Each total is the smallest sum of distances for that many matched points and positions.
        private static double[,] CalculateTotals(
            List<double[]> positions,
            List<MapboxTracepoint> matchedTracepoints)
        {
            var totals = new double[matchedTracepoints.Count + 1, positions.Count + 1];

            for (int matched = 1; matched <= matchedTracepoints.Count; matched++)
            {
                totals[matched, matched - 1] = double.PositiveInfinity;

                for (int position = matched; position <= positions.Count; position++)
                {
                    double distance = CalculateDistance(
                        positions[position - 1],
                        matchedTracepoints[matched - 1].Location);

                    totals[matched, position] = Math.Min(
                        totals[matched, position - 1],
                        totals[matched - 1, position - 1] + distance);
                }
            }

            return totals;
        }

        // Points of a trace are close together, so a flat map is precise enough to compare them.
        private static double CalculateDistance(double[] position, double[] otherPosition)
        {
            double longitudeScale = Math.Cos(double.DegreesToRadians(position[1]));

            return double.Hypot(
                (position[0] - otherPosition[0]) * longitudeScale,
                position[1] - otherPosition[1]);
        }

        private static double[] ReadPosition(string coordinate)
        {
            return coordinate.Split(',')
                .Select(number => double.Parse(number, CultureInfo.InvariantCulture))
                    .ToArray();
        }
    }
}
