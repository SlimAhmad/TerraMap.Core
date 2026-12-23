// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds
{
    internal partial class LocationFeedService : ILocationFeedService
    {
        private readonly ILocationFeedBroker locationFeedBroker;
        private readonly ILoggingBroker loggingBroker;

        public LocationFeedService(ILocationFeedBroker locationFeedBroker, ILoggingBroker loggingBroker)
        {
            this.locationFeedBroker = locationFeedBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Location> AddLocationAsync(
            Location location,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateLocationOnAdd(location);


            LocationEntry newestEntry = await this.locationFeedBroker.SelectNewestEntryAsync(cancellationToken);

            return newestEntry.Location?.RecordedAt >= location.RecordedAt
                ? newestEntry.Location
                : await this.locationFeedBroker.InsertOrReplaceLocationAsync(location, cancellationToken);
        }, cancellationToken);

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateLocationRequestIsNotNull(locationRequest);

            LocationEntry locationEntry =
                await this.locationFeedBroker.SelectNewestEntryAsync(cancellationToken);

            while (IsRecordedAfter(locationEntry.Location, locationRequest.RecordedAfter) is false)
            {
                locationEntry =
                    await this.locationFeedBroker.SelectNextEntryAsync(locationEntry, cancellationToken);
            }

            return locationEntry.Location;
        }, cancellationToken);

        private static bool IsRecordedAfter(Location location, DateTimeOffset? recordedAfter) =>
            recordedAfter is null || location?.RecordedAt > recordedAfter;
    }
}
