// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds
{
    // A removed vehicle keeps its last location, so that a late one doesn't bring it back.
    internal class VehicleLocationEntry
    {
        public long Version { get; set; }
        public VehicleLocation VehicleLocation { get; set; }
        public bool IsRemoved { get; set; }
    }
}
