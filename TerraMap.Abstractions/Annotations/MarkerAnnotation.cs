// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Annotations
{
    /// <summary>
    /// Represents a marker at one position.
    /// </summary>
    public class MarkerAnnotation
    {
        /// <summary>
        /// Gets or sets the id, unique within the map.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the position.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the id of the image to show.
        /// </summary>
        public string ImageId { get; set; }

        /// <summary>
        /// Gets or sets the rotation in degrees clockwise from north, or null to face the direction
        /// in which the marker moves.
        /// </summary>
        public double? Rotation { get; set; }

        /// <summary>
        /// Gets or sets the text next to the marker, or null. <c>TerraMap.Markers</c> doesn't draw it yet.
        /// </summary>
        public string Label { get; set; }
    }
}
