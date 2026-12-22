// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Annotations
{
    /// <summary>
    /// Represents a filled area.
    /// </summary>
    public class PolygonAnnotation
    {
        /// <summary>
        /// Gets or sets the id, unique within the map.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the area.
        /// </summary>
        public Polygon Polygon { get; set; }

        /// <summary>
        /// Gets or sets the fill color as #RRGGBB or #RRGGBBAA.
        /// </summary>
        public string FillColor { get; set; }

        /// <summary>
        /// Gets or sets the outline color as #RRGGBB or #RRGGBBAA.
        /// </summary>
        public string OutlineColor { get; set; }
    }
}
