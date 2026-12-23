// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.LocationFeeds
{
    public partial class LocationFeedServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData(-1)]
        public async Task ShouldRetrieveNewestLocationAsync(int? seconds)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var newestEntry = new LocationEntry();
            newestEntry.Location = CreateLocation(DateTimeOffset.UtcNow);
            var locationRequest = new LocationRequest();

            locationRequest.RecordedAfter =
                seconds is null ? null : newestEntry.Location.RecordedAt.AddSeconds(seconds.Value);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(cancellationToken))
                    .ReturnsAsync(newestEntry);

            // when
            Location actualLocation =
                await this.locationFeedService.RetrieveLocationAsync(locationRequest, cancellationToken);

            // then
            actualLocation.Should().BeSameAs(newestEntry.Location);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoLocationIfNoneIsKnownAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(cancellationToken))
                    .ReturnsAsync(new LocationEntry());

            // when
            Location actualLocation =
                await this.locationFeedService.RetrieveLocationAsync(
                    new LocationRequest(),
                    cancellationToken);

            // then
            actualLocation.Should().BeNull();
        }

        [Fact]
        public async Task ShouldWaitForNewerLocationOnRetrieveAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var locationRequest = new LocationRequest();
            locationRequest.RecordedAfter = DateTimeOffset.UtcNow;
            var emptyEntry = new LocationEntry();
            var sameEntry = new LocationEntry();
            sameEntry.Location = CreateLocation(locationRequest.RecordedAfter.Value);
            var newerEntry = new LocationEntry();
            newerEntry.Location = CreateLocation(locationRequest.RecordedAfter.Value.AddSeconds(1));

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(cancellationToken))
                    .ReturnsAsync(emptyEntry);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNextEntryAsync(emptyEntry, cancellationToken))
                    .ReturnsAsync(sameEntry);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNextEntryAsync(sameEntry, cancellationToken))
                    .ReturnsAsync(newerEntry);

            // when
            Location actualLocation =
                await this.locationFeedService.RetrieveLocationAsync(locationRequest, cancellationToken);

            // then
            actualLocation.Should().BeSameAs(newerEntry.Location);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(cancellationToken),
                    Times.Once);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNextEntryAsync(It.IsAny<LocationEntry>(), cancellationToken),
                    Times.Exactly(2));

            VerifyNoOtherCalls();
        }
    }
}
