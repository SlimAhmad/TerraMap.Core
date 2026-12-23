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
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();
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
            ValueTask<Location> retrieveLocationTask =
                this.locationFeedService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationFeedDependencyException actualLocationFeedDependencyException =
                await Assert.ThrowsAsync<LocationFeedDependencyException>(
                    retrieveLocationTask.AsTask);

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
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationFeedService.RetrieveLocationAsync(
                    someLocationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveLocationTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedLocationFeedServiceException =
                new FailedLocationFeedServiceException(
                    message: "Failed location feed service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedLocationFeedServiceException =
                new LocationFeedServiceException(
                    message: "Location feed service error occurred, contact support.",
                    innerException: failedLocationFeedServiceException);

            this.locationFeedBrokerMock.Setup(broker =>
                broker.SelectNewestEntryAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationFeedService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationFeedServiceException actualLocationFeedServiceException =
                await Assert.ThrowsAsync<LocationFeedServiceException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationFeedServiceException.Should().BeEquivalentTo(
                expectedLocationFeedServiceException);

            this.locationFeedBrokerMock.Verify(broker =>
                broker.SelectNewestEntryAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationFeedServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
