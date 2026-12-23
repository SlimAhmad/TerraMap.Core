// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.LocationFeeds
{
    public partial class LocationFeedServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            Location someLocation = CreateLocation(DateTimeOffset.UtcNow);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutLocationFeedException =
                new TimeoutLocationFeedException(
                    message: "Failed location feed timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedLocationFeedDependencyException =
                new LocationFeedDependencyException(
                    message: "Location feed dependency error occurred, contact support.",
                    innerException: timeoutLocationFeedException);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Location> addLocationTask =
                this.locationFeedService.AddLocationAsync(
                    someLocation,
                    TestContext.Current.CancellationToken);

            LocationFeedDependencyException actualLocationFeedDependencyException =
                await Assert.ThrowsAsync<LocationFeedDependencyException>(
                    addLocationTask.AsTask);

            // then
            actualLocationFeedDependencyException.Should().BeEquivalentTo(
                expectedLocationFeedDependencyException);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationFeedDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAddAsync()
        {
            // given
            Location someLocation = CreateLocation(DateTimeOffset.UtcNow);
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Location> addLocationTask =
                this.locationFeedService.AddLocationAsync(
                    someLocation,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addLocationTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
