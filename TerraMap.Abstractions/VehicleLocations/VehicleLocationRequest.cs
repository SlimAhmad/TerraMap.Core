// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.VehicleLocations
{
    /// <summary>
    /// Represents what to ask a vehicle location provider for.
    /// </summary>
    public class VehicleLocationRequest
    {
        /// <summary>
        /// Gets or sets the version after which vehicles must have changed, or null for every vehicle
        /// that is known now. Take it from <see cref="VehicleLocationUpdate.Version"/> of the last
        /// update. The provider waits until a vehicle has changed.
        /// </summary>
        public long? ChangedAfterVersion { get; set; }
    }
}
