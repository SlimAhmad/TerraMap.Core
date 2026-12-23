// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;

namespace TerraMap.Providers.LocationFeed.Brokers.LocationFeeds
{
    // Each entry knows the one after it, so a caller that waits for the next one can't miss it.
    internal sealed class LocationFeedBroker : ILocationFeedBroker
    {
        private LocationEntry newestEntry = new LocationEntry();

        public async ValueTask<Location> InsertOrReplaceLocationAsync(
            Location location,
            CancellationToken cancellationToken = default)
        {
            var locationEntry = new LocationEntry();
            locationEntry.Location = location;
            LocationEntry previousEntry = Interlocked.Exchange(ref this.newestEntry, locationEntry);
            previousEntry.NextEntrySource.SetResult(locationEntry);

            return location;
        }

        public async ValueTask<LocationEntry> SelectNewestEntryAsync(CancellationToken cancellationToken = default) =>
            Volatile.Read(ref this.newestEntry);

        public async ValueTask<LocationEntry> SelectNextEntryAsync(
            LocationEntry locationEntry,
            CancellationToken cancellationToken = default)
        {
            return await locationEntry.NextEntrySource.Task.WaitAsync(cancellationToken);
        }
    }
}
