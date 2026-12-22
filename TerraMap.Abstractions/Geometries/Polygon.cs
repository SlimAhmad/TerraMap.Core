// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents an area with one outer ring and any number of holes.
    /// </summary>
    public class Polygon : IGeometry
    {
        /// <summary>
        /// Gets or sets the coordinates of the outer ring. Repeating the first coordinate at
        /// the end is optional.
        /// </summary>
        public List<Coordinate> OuterRing { get; set; }

        /// <summary>
        /// Gets or sets the rings that are cut out of the area.
        /// </summary>
        public List<List<Coordinate>> Holes { get; set; }
    }
}
