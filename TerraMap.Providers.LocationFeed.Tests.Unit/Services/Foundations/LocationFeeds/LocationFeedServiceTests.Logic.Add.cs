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
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldAddLocationAsync(bool isFirst)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            Location inputLocation = CreateLocation(time);
            Location expectedLocation = inputLocation.DeepClone();
            var newestEntry = new LocationEntry();
            newestEntry.Location = isFirst ? null : CreateLocation(time.AddSeconds(-1));

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(cancellationToken))
                    .ReturnsAsync(newestEntry);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.InsertOrReplaceLocationAsync(inputLocation, cancellationToken))
                    .ReturnsAsync(inputLocation);

            // when
            Location actualLocation =
                await this.locationFeedService.AddLocationAsync(inputLocation, cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(expectedLocation);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(cancellationToken),
                    Times.Once);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.InsertOrReplaceLocationAsync(inputLocation, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task ShouldKeepNewestLocationOnAddIfLocationIsNotNewerAsync(int seconds)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var newestEntry = new LocationEntry();
            newestEntry.Location = CreateLocation(DateTimeOffset.UtcNow);
            Location lateLocation = CreateLocation(newestEntry.Location.RecordedAt.AddSeconds(seconds));

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(cancellationToken))
                    .ReturnsAsync(newestEntry);

            // when
            Location actualLocation =
                await this.locationFeedService.AddLocationAsync(lateLocation, cancellationToken);

            // then
            actualLocation.Should().BeSameAs(newestEntry.Location);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
