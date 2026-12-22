// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents a connected line through two or more coordinates.
    /// </summary>
    public class LineString : IGeometry
    {
        /// <summary>
        /// Gets or sets the coordinates of the line, in order.
        /// </summary>
        public List<Coordinate> Coordinates { get; set; }
    }
}
