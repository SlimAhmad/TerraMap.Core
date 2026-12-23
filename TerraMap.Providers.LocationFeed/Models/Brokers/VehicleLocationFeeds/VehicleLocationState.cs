// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Immutable;
using System.Threading.Tasks;

namespace TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds
{
    internal class VehicleLocationState
    {
        public long Version { get; set; }

        public ImmutableDictionary<string, VehicleLocationEntry> Entries { get; set; } =
            ImmutableDictionary<string, VehicleLocationEntry>.Empty;

        public TaskCompletionSource<VehicleLocationState> NextStateSource { get; } =
            new TaskCompletionSource<VehicleLocationState>(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
