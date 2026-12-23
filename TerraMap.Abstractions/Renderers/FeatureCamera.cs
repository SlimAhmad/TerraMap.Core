// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Layers;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Represents how the camera looks at a feature that it follows.
    /// </summary>
    public class FeatureCamera
    {
        /// <summary>
        /// Gets or sets the zoom level.
        /// </summary>
        public double Zoom { get; set; }

        /// <summary>
        /// Gets or sets the tilt in degrees. Zero looks straight down.
        /// </summary>
        public double Pitch { get; set; }

        /// <summary>
        /// Gets or sets the name in <see cref="MapFeature.Properties"/> that holds a rotation in
        /// degrees, or null. The map turns with this rotation, so the feature always points up.
        /// Null keeps north up.
        /// </summary>
        public string BearingPropertyName { get; set; }
    }
}
