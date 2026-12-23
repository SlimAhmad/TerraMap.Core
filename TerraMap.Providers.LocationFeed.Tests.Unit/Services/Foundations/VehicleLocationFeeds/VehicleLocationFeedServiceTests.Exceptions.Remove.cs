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
        public async Task ShouldThrowDependencyExceptionOnRemoveIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();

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
            ValueTask<VehicleLocation> removeVehicleLocationTask =
                this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedDependencyException actualVehicleLocationFeedDependencyException =
                await Assert.ThrowsAsync<VehicleLocationFeedDependencyException>(
                    removeVehicleLocationTask.AsTask);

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
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRemoveAsync()
        {
            // given
            string someVehicleId = GetRandomString();

            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<VehicleLocation> removeVehicleLocationTask =
                this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    someVehicleId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                removeVehicleLocationTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();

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
            ValueTask<VehicleLocation> removeVehicleLocationTask =
                this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedServiceException actualVehicleLocationFeedServiceException =
                await Assert.ThrowsAsync<VehicleLocationFeedServiceException>(
                    removeVehicleLocationTask.AsTask);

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
