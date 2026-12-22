// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class PolygonExtensions
    {
        internal static IEnumerable<List<Coordinate>> GetRings(this Polygon polygon) =>
            [polygon.OuterRing, .. polygon.Holes ?? []];
    }
}
