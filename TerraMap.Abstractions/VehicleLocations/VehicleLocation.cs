// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;

namespace TerraMap.Abstractions.VehicleLocations
{
    /// <summary>
    /// Represents where one vehicle of many is.
    /// </summary>
    public class VehicleLocation
    {
        /// <summary>
        /// Gets or sets what the app knows the vehicle by. It can be the id of its driver.
        /// </summary>
        public string VehicleId { get; set; }

        /// <summary>
        /// Gets or sets where the vehicle is and when that was recorded.
        /// </summary>
        public Location Location { get; set; }
    }
}
