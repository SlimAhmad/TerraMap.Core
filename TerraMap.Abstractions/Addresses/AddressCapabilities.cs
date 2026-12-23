// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Addresses
{
    /// <summary>
    /// Describes what an address provider can do.
    /// </summary>
    public class AddressCapabilities
    {
        /// <summary>
        /// Gets or sets whether the provider can find the address at a coordinate.
        /// </summary>
        public bool IsCoordinateSupported { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can keep to an area.
        /// </summary>
        public bool IsBoundsSupported { get; set; }

        /// <summary>
        /// Gets or sets whether the provider can keep to countries.
        /// </summary>
        public bool IsCountryCodesSupported { get; set; }

        /// <summary>
        /// Gets or sets how many results one request may ask for.
        /// </summary>
        public int MaximumResultCount { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible with the addresses, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
