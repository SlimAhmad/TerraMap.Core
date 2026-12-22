// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.Geometries
{
    /// <summary>
    /// Represents several polygons that belong to one feature.
    /// </summary>
    public class MultiPolygon : IGeometry
    {
        /// <summary>
        /// Gets or sets the polygons.
        /// </summary>
        public List<Polygon> Polygons { get; set; }
    }
}
