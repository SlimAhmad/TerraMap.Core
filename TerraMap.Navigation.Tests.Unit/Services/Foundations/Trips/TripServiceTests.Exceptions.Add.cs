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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Trips
{
    public partial class TripServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTripException =
                new TimeoutTripException(
                    message: "Failed trip timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTripDependencyException =
                new TripDependencyException(
                    message: "Trip dependency error occurred, contact support.",
                    innerException: timeoutTripException);

            this.tripStorageBrokerMock.Setup(broker =>
                broker.InsertTripAsync(
                    It.IsAny<Trip>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> addTripTask =
                this.tripService.AddTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripDependencyException actualTripDependencyException =
                await Assert.ThrowsAsync<TripDependencyException>(
                    addTripTask.AsTask);

            // then
            actualTripDependencyException.Should().BeEquivalentTo(
                expectedTripDependencyException);

            this.tripStorageBrokerMock.Verify(broker =>
                broker.InsertTripAsync(
                    It.IsAny<Trip>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAddAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> addTripTask =
                this.tripService.AddTripAsync(
                    someTrip,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addTripTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var serviceException = new Exception(GetRandomString());

            var failedTripServiceException =
                new FailedTripServiceException(
                    message: "Failed trip service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripServiceException =
                new TripServiceException(
                    message: "Trip service error occurred, contact support.",
                    innerException: failedTripServiceException);

            this.tripStorageBrokerMock.Setup(broker =>
                broker.InsertTripAsync(
                    It.IsAny<Trip>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> addTripTask =
                this.tripService.AddTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripServiceException actualTripServiceException =
                await Assert.ThrowsAsync<TripServiceException>(
                    addTripTask.AsTask);

            // then
            actualTripServiceException.Should().BeEquivalentTo(
                expectedTripServiceException);

            this.tripStorageBrokerMock.Verify(broker =>
                broker.InsertTripAsync(
                    It.IsAny<Trip>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
