// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Addresses
{
    /// <summary>
    /// Represents a postal address and where it is. A part that isn't known is null.
    /// </summary>
    public class Address
    {
        /// <summary>
        /// Gets or sets the whole address as one text.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the number of the house.
        /// </summary>
        public string HouseNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the street.
        /// </summary>
        public string Street { get; set; }

        /// <summary>
        /// Gets or sets the city, town or village.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the state, province or region.
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// Gets or sets the postal code.
        /// </summary>
        public string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the country.
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets the two-letter ISO 3166-1 code of the country in capitals.
        /// </summary>
        public string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets where the address is.
        /// </summary>
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the area that the address covers, or null if it isn't known.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }
    }
}
