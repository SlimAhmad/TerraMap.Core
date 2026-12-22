// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents the space in pixels to keep clear on each side of the map.
    /// </summary>
    public class MapPadding
    {
        /// <summary>
        /// Gets or sets the space on the left side.
        /// </summary>
        public double Left { get; set; }

        /// <summary>
        /// Gets or sets the space on the top side.
        /// </summary>
        public double Top { get; set; }

        /// <summary>
        /// Gets or sets the space on the right side.
        /// </summary>
        public double Right { get; set; }

        /// <summary>
        /// Gets or sets the space on the bottom side.
        /// </summary>
        public double Bottom { get; set; }
    }
}
