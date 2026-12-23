// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.VehicleLocations
{
    /// <summary>
    /// Represents the vehicles that changed. A vehicle that moved several times is in it once, with
    /// its newest location.
    /// </summary>
    public class VehicleLocationUpdate
    {
        /// <summary>
        /// Gets or sets the version of the locations. To get what changes next, ask again with it in
        /// <see cref="VehicleLocationRequest.ChangedAfterVersion"/>.
        /// </summary>
        public long Version { get; set; }

        /// <summary>
        /// Gets or sets the newest location of each vehicle that was added or that moved.
        /// </summary>
        public List<VehicleLocation> VehicleLocations { get; set; } = [];

        /// <summary>
        /// Gets or sets the ids of the vehicles that were removed.
        /// </summary>
        public List<string> RemovedVehicleIds { get; set; } = [];
    }
}
