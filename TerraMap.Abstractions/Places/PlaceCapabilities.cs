// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Places
{
    /// <summary>
    /// Describes what a place provider can do.
    /// </summary>
    public class PlaceCapabilities
    {
        /// <summary>
        /// Gets or sets whether the provider can look around a coordinate first.
        /// </summary>
        public bool IsCenterSupported { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can keep to an area.
        /// </summary>
        public bool IsBoundsSupported { get; set; }

        /// <summary>
        /// Gets or sets how many results one request may ask for.
        /// </summary>
        public int MaximumResultCount { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible with the places, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
