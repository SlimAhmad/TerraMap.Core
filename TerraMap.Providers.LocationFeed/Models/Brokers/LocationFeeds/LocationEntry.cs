// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds
{
    internal class LocationEntry
    {
        public Location Location { get; set; }

        public TaskCompletionSource<LocationEntry> NextEntrySource { get; } =
            new TaskCompletionSource<LocationEntry>(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
