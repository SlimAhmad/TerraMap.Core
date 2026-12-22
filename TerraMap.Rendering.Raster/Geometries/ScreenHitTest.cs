// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class ScreenHitTest
    {
        internal static double GetDistance(ScreenPoint startPoint, ScreenPoint endPoint) =>
            Math.Sqrt(Math.Pow(endPoint.X - startPoint.X, 2) + Math.Pow(endPoint.Y - startPoint.Y, 2));

        internal static double GetDistanceToLine(ScreenPoint screenPoint, IReadOnlyList<ScreenPoint> linePoints)
        {
            double distance = double.PositiveInfinity;

            for (int index = 1; index < linePoints.Count; index++)
            {
                double segmentDistance =
                    GetDistanceToSegment(screenPoint, linePoints[index - 1], linePoints[index]);

                distance = Math.Min(distance, segmentDistance);
            }

            return distance;
        }

        internal static bool IsInsideRings(
            ScreenPoint screenPoint,
            IEnumerable<IReadOnlyList<ScreenPoint>> rings)
        {
            bool isInside = false;

            foreach (IReadOnlyList<ScreenPoint> ring in rings)
            {
                for (int index = 0, previous = ring.Count - 1; index < ring.Count; previous = index++)
                {
                    if (CrossesEdge(screenPoint, ring[index], ring[previous]))
                    {
                        isInside = !isInside;
                    }
                }
            }

            return isInside;
        }

        private static bool CrossesEdge(ScreenPoint point, ScreenPoint start, ScreenPoint end)
        {
            return start.Y > point.Y != end.Y > point.Y
                && point.X < (end.X - start.X) * (point.Y - start.Y) / (end.Y - start.Y) + start.X;
        }

        private static double GetDistanceToSegment(ScreenPoint point, ScreenPoint start, ScreenPoint end)
        {
            double lengthX = end.X - start.X;
            double lengthY = end.Y - start.Y;
            double squaredLength = lengthX * lengthX + lengthY * lengthY;

            if (squaredLength == 0)
            {
                return GetDistance(point, start);
            }

            double fraction = Math.Clamp(
                ((point.X - start.X) * lengthX + (point.Y - start.Y) * lengthY) / squaredLength,
                min: 0,
                max: 1);

            return GetDistance(
                point,
                new ScreenPoint(X: start.X + fraction * lengthX, Y: start.Y + fraction * lengthY));
        }
    }
}
