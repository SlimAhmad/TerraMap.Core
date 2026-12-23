// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Markers.Models.Routes
{
    /// <summary>
    /// Represents the route of a marker. The part that the marker has travelled gets its own color.
    /// </summary>
    public class MarkerRoute
    {
        /// <summary>
        /// Gets or sets the id of the marker. The marker may be added later.
        /// </summary>
        public string MarkerId { get; set; }

        /// <summary>
        /// Gets or sets the line of the route, from its start to its end.
        /// </summary>
        public List<Coordinate> Coordinates { get; set; }

        /// <summary>
        /// Gets or sets the color of the part that is still ahead.
        /// </summary>
        public string RemainingColor { get; set; } = "#1A73E8";

        /// <summary>
        /// Gets or sets the color of the part that the marker has travelled.
        /// </summary>
        public string TravelledColor { get; set; } = "#9AA0A6";

        /// <summary>
        /// Gets or sets the width of the line in pixels.
        /// </summary>
        public double Width { get; set; } = 6;

        /// <summary>
        /// Gets or sets a value indicating whether the route lies on the ground, so that the buildings,
        /// trees and names of a map in 3D stand in front of it. See <see cref="MapLayer.IsOnGround"/>.
        /// </summary>
        public bool IsOnGround { get; set; }
    }
}
