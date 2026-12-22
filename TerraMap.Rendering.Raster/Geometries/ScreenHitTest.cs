// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class ScreenHitTest
    {
        internal static double GetDistance(ScreenPoint startPoint, ScreenPoint endPoint) =>
            throw new System.NotImplementedException();

        internal static double GetDistanceToLine(ScreenPoint screenPoint, IReadOnlyList<ScreenPoint> linePoints) =>
            throw new System.NotImplementedException();

        internal static bool IsInsideRings(
            ScreenPoint screenPoint,
            IEnumerable<IReadOnlyList<ScreenPoint>> rings) =>
            throw new System.NotImplementedException();
    }
}
