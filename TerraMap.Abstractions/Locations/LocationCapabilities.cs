// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Locations
{
    /// <summary>
    /// Describes what a location provider can tell.
    /// </summary>
    public class LocationCapabilities
    {
        /// <summary>
        /// Gets or sets whether the provider can tell the heading.
        /// </summary>
        public bool IsHeadingSupported { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can tell the speed.
        /// </summary>
        public bool IsSpeedSupported { get; set; }
    }
}
