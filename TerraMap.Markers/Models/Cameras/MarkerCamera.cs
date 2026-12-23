// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using TerraMap.Abstractions.Annotations;

namespace TerraMap.Markers.Models.Cameras
{
    /// <summary>
    /// Represents how the camera looks at a marker that it follows.
    /// </summary>
    public class MarkerCamera
    {
        /// <summary>
        /// Gets or sets the id of the marker. The marker may be added later.
        /// </summary>
        public string MarkerId { get; set; }

        /// <summary>
        /// Gets or sets the zoom level. Streets with their names are easy to read at 16.
        /// </summary>
        public double Zoom { get; set; } = 16;

        /// <summary>
        /// Gets or sets the tilt in degrees. Zero looks straight down, and is the only value that the
        /// raster renderer takes.
        /// </summary>
        public double Pitch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the map turns with the
        /// <see cref="MarkerAnnotation.Rotation"/> of the marker, so a vehicle always drives up the
        /// screen. False keeps north up.
        /// </summary>
        public bool IsHeadingUp { get; set; }
    }
}
