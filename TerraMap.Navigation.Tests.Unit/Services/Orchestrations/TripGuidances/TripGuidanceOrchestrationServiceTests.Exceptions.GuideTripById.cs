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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripGuidances
{
    public partial class TripGuidanceOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnGuideByIdIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripGuidanceOrchestrationDependencyValidationException =
                new TripGuidanceOrchestrationDependencyValidationException(
                    message: "Trip guidance orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> guideTripByIdTask =
                this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyValidationException
                actualTripGuidanceOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyValidationException>(
                    guideTripByIdTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyValidationException);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnGuideByIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripGuidanceOrchestrationDependencyException =
                new TripGuidanceOrchestrationDependencyException(
                    message: "Trip guidance orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> guideTripByIdTask =
                this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyException actualTripGuidanceOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyException>(
                    guideTripByIdTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyException);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnGuideByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTripGuidanceOrchestrationException =
                new TimeoutTripGuidanceOrchestrationException(
                    message: "Failed trip guidance orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTripGuidanceOrchestrationDependencyException =
                new TripGuidanceOrchestrationDependencyException(
                    message: "Trip guidance orchestration dependency error occurred, contact support.",
                    innerException: timeoutTripGuidanceOrchestrationException);

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> guideTripByIdTask =
                this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyException actualTripGuidanceOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyException>(
                    guideTripByIdTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyException);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnGuideByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> guideTripByIdTask =
                this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    someTripId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                guideTripByIdTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnGuideByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedTripGuidanceOrchestrationServiceException =
                new FailedTripGuidanceOrchestrationServiceException(
                    message: "Failed trip guidance orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripGuidanceOrchestrationServiceException =
                new TripGuidanceOrchestrationServiceException(
                    message: "Trip guidance orchestration service error occurred, contact support.",
                    innerException: failedTripGuidanceOrchestrationServiceException);

            this.tripProcessingServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> guideTripByIdTask =
                this.tripGuidanceOrchestrationService.GuideTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationServiceException actualTripGuidanceOrchestrationServiceException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationServiceException>(
                    guideTripByIdTask.AsTask);

            // then
            actualTripGuidanceOrchestrationServiceException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationServiceException);

            this.tripProcessingServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
