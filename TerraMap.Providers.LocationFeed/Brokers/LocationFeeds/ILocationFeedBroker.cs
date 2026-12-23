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
    internal interface ILocationFeedBroker
    {
        ValueTask<Location> InsertOrReplaceLocationAsync(
            Location location,
            CancellationToken cancellationToken = default);

        ValueTask<LocationEntry> SelectNewestEntryAsync(CancellationToken cancellationToken = default);

        ValueTask<LocationEntry> SelectNextEntryAsync(
            LocationEntry locationEntry,
            CancellationToken cancellationToken = default);
    }
}
