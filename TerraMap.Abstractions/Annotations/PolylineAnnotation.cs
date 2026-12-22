// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Annotations
{
    /// <summary>
    /// Represents a line, such as a route.
    /// </summary>
    public class PolylineAnnotation
    {
        /// <summary>
        /// Gets or sets the id, unique within the map.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the line.
        /// </summary>
        public LineString LineString { get; set; }

        /// <summary>
        /// Gets or sets the line color as #RRGGBB or #RRGGBBAA.
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// Gets or sets the width in pixels.
        /// </summary>
        public double Width { get; set; }
    }
}
