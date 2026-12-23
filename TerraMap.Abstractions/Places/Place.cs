// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Places
{
    /// <summary>
    /// Represents a place that people go to, such as a shop, a hospital or a park.
    /// </summary>
    public class Place
    {
        /// <summary>
        /// Gets or sets the name of the place, or null if it has none.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the kind of the place in the provider's words, or null if it isn't known.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets where the place is.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the address of the place, or null if it isn't known.
        /// </summary>
        public Address Address { get; set; }
    }
}
