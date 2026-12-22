// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents the size of the map on the screen.
    /// </summary>
    public class MapViewport
    {
        /// <summary>
        /// Gets or sets the width in device-independent pixels.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Gets or sets the height in device-independent pixels.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Gets or sets the number of physical pixels per device-independent pixel.
        /// </summary>
        public double PixelRatio { get; set; }
    }
}
