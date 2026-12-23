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
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.VehicleLocationFeeds
{
    public partial class VehicleLocationFeedServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            List<VehicleLocation> someVehicleLocations =
                [CreateVehicleLocation(GetRandomString(), DateTimeOffset.UtcNow)];

            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutVehicleLocationFeedException =
                new TimeoutVehicleLocationFeedException(
                    message: "Failed vehicle location feed timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedVehicleLocationFeedDependencyException =
                new VehicleLocationFeedDependencyException(
                    message: "Vehicle location feed dependency error occurred, contact support.",
                    innerException: timeoutVehicleLocationFeedException);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<VehicleLocation>> addVehicleLocationsTask =
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    someVehicleLocations,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedDependencyException actualVehicleLocationFeedDependencyException =
                await Assert.ThrowsAsync<VehicleLocationFeedDependencyException>(
                    addVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationFeedDependencyException.Should().BeEquivalentTo(
                expectedVehicleLocationFeedDependencyException);

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationFeedDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAddAsync()
        {
            // given
            List<VehicleLocation> someVehicleLocations =
                [CreateVehicleLocation(GetRandomString(), DateTimeOffset.UtcNow)];

            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<VehicleLocation>> addVehicleLocationsTask =
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    someVehicleLocations,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addVehicleLocationsTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            List<VehicleLocation> someVehicleLocations =
                [CreateVehicleLocation(GetRandomString(), DateTimeOffset.UtcNow)];

            var serviceException = new Exception(GetRandomString());

            var failedVehicleLocationFeedServiceException =
                new FailedVehicleLocationFeedServiceException(
                    message: "Failed vehicle location feed service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedVehicleLocationFeedServiceException =
                new VehicleLocationFeedServiceException(
                    message: "Vehicle location feed service error occurred, contact support.",
                    innerException: failedVehicleLocationFeedServiceException);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<VehicleLocation>> addVehicleLocationsTask =
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    someVehicleLocations,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedServiceException actualVehicleLocationFeedServiceException =
                await Assert.ThrowsAsync<VehicleLocationFeedServiceException>(
                    addVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationFeedServiceException.Should().BeEquivalentTo(
                expectedVehicleLocationFeedServiceException);

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationFeedServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
