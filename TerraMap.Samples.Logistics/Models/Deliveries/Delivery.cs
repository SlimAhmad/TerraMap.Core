// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Logistics.Models.Deliveries
{
    public class Delivery
    {
        public string Name { get; set; }
        public Coordinate Location { get; set; }
        public int ParcelCount { get; set; }

        /// <summary>
        /// Gets or sets the hour from which the delivery is welcome, or null for the whole day.
        /// </summary>
        public int? OpeningHour { get; set; }

        /// <summary>
        /// Gets or sets whether only a refrigerated van can bring it.
        /// </summary>
        public bool IsCold { get; set; }
    }
}
