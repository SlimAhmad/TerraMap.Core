// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.LocationFeed.Models.Configurations;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.Locations
{
    public sealed partial class LocationClientTests : IAsyncDisposable
    {
        private readonly LocationFeedProvider locationFeedProvider;
        private readonly TerraMapClient terraMapClient;

        public LocationClientTests()
        {
            this.locationFeedProvider = new LocationFeedProvider(new LocationFeedConfiguration());
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.LocationProvider = this.locationFeedProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync() =>
            await this.terraMapClient.DisposeAsync();

        private static Location CreateLocation(DateTimeOffset recordedAt, double? accuracyInMeters = null)
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = recordedAt,
                AccuracyInMeters = accuracyInMeters
            };
        }
    }
}
