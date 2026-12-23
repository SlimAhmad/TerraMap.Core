// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.Locations
{
    public sealed partial class LocationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveNewestLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Location newestLocation = CreateLocation(DateTimeOffset.UtcNow);
            Location lateLocation = CreateLocation(newestLocation.RecordedAt.AddSeconds(-5));
            await this.locationFeedProvider.AddLocationAsync(newestLocation, cancellationToken);
            await this.locationFeedProvider.AddLocationAsync(lateLocation, cancellationToken);

            // when
            Location actualLocation = await this.terraMapClient.LocationClient.RetrieveLocationAsync(
                new LocationRequest(),
                cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(newestLocation);
        }

        [Fact]
        public async Task ShouldWaitForAccurateNewLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            Location accurateLocation = CreateLocation(time.AddSeconds(2), accuracyInMeters: 5);

            await this.locationFeedProvider.AddLocationAsync(
                CreateLocation(time, accuracyInMeters: 5),
                cancellationToken);

            var locationRequest = new LocationRequest
            {
                RecordedAfter = time,
                MaximumErrorInMeters = 10
            };

            // when
            Task<Location> retrieveLocationTask =
                this.terraMapClient.LocationClient.RetrieveLocationAsync(
                    locationRequest,
                    cancellationToken).AsTask();

            await this.locationFeedProvider.AddLocationAsync(
                CreateLocation(time.AddSeconds(1), accuracyInMeters: 50),
                cancellationToken);

            bool isWaiting = retrieveLocationTask.IsCompleted is false;
            await this.locationFeedProvider.AddLocationAsync(accurateLocation, cancellationToken);
            Location actualLocation = await retrieveLocationTask;

            // then
            isWaiting.Should().BeTrue();
            actualLocation.Should().BeEquivalentTo(accurateLocation);
        }
    }
}
