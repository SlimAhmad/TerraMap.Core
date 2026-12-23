// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Addresses
{
    /// <summary>
    /// Represents what to ask an address provider for: either the addresses that match a text, or
    /// the address at a coordinate.
    /// </summary>
    public class AddressRequest
    {
        /// <summary>
        /// Gets or sets the text to look for, or null to look at a coordinate.
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets where to look for an address, or null to look for a text.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the area that addresses must be in, or null for the whole world.
        /// It applies only to a text.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }

        /// <summary>
        /// Gets or sets the countries that addresses must be in as two-letter ISO 3166-1 codes, for
        /// example "NG", or null for all countries. It applies only to a text.
        /// </summary>
        public List<string> CountryCodes { get; set; }

        /// <summary>
        /// Gets or sets the language of the results, for example "en", or null for the provider's
        /// default.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets how many results to return at most.
        /// </summary>
        public int MaximumResultCount { get; set; } = 5;
    }
}
