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
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripPlannings
{
    public partial class TripPlanningOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStopByIdIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripPlanningOrchestrationDependencyValidationException =
                new TripPlanningOrchestrationDependencyValidationException(
                    message: "Trip planning orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tripProcessingServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> stopTripByIdTask =
                this.tripPlanningOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyValidationException
                actualTripPlanningOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyValidationException>(
                    stopTripByIdTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyValidationException);

            this.tripProcessingServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStopByIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripPlanningOrchestrationDependencyException =
                new TripPlanningOrchestrationDependencyException(
                    message: "Trip planning orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tripProcessingServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> stopTripByIdTask =
                this.tripPlanningOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    stopTripByIdTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyException);

            this.tripProcessingServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStopByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTripPlanningOrchestrationException =
                new TimeoutTripPlanningOrchestrationException(
                    message: "Failed trip planning orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTripPlanningOrchestrationDependencyException =
                new TripPlanningOrchestrationDependencyException(
                    message: "Trip planning orchestration dependency error occurred, contact support.",
                    innerException: timeoutTripPlanningOrchestrationException);

            this.tripProcessingServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> stopTripByIdTask =
                this.tripPlanningOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    stopTripByIdTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyException);

            this.tripProcessingServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStopByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> stopTripByIdTask =
                this.tripPlanningOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stopTripByIdTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStopByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedTripPlanningOrchestrationServiceException =
                new FailedTripPlanningOrchestrationServiceException(
                    message: "Failed trip planning orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripPlanningOrchestrationServiceException =
                new TripPlanningOrchestrationServiceException(
                    message: "Trip planning orchestration service error occurred, contact support.",
                    innerException: failedTripPlanningOrchestrationServiceException);

            this.tripProcessingServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> stopTripByIdTask =
                this.tripPlanningOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationServiceException actualTripPlanningOrchestrationServiceException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationServiceException>(
                    stopTripByIdTask.AsTask);

            // then
            actualTripPlanningOrchestrationServiceException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationServiceException);

            this.tripProcessingServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
