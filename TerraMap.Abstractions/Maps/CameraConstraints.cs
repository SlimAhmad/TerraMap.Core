// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents the limits that the camera must stay within.
    /// </summary>
    public class CameraConstraints
    {
        /// <summary>
        /// Gets or sets the lowest zoom level.
        /// </summary>
        public double MinimumZoom { get; set; }

        /// <summary>
        /// Gets or sets the highest zoom level.
        /// </summary>
        public double MaximumZoom { get; set; }

        /// <summary>
        /// Gets or sets the highest tilt in degrees.
        /// </summary>
        public double MaximumPitch { get; set; }

        /// <summary>
        /// Gets or sets the area the center must stay in, or null for no limit.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }
    }
}
