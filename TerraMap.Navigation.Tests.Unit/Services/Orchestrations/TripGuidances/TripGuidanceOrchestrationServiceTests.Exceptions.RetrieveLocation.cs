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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();

            var expectedTripGuidanceOrchestrationDependencyValidationException =
                new TripGuidanceOrchestrationDependencyValidationException(
                    message: "Trip guidance orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyValidationException
                actualTripGuidanceOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyValidationException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();

            var expectedTripGuidanceOrchestrationDependencyException =
                new TripGuidanceOrchestrationDependencyException(
                    message: "Trip guidance orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyException actualTripGuidanceOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = new LocationRequest();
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

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationDependencyException actualTripGuidanceOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualTripGuidanceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationDependencyException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationDependencyException))),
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
                this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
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

            var failedTripGuidanceOrchestrationServiceException =
                new FailedTripGuidanceOrchestrationServiceException(
                    message: "Failed trip guidance orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripGuidanceOrchestrationServiceException =
                new TripGuidanceOrchestrationServiceException(
                    message: "Trip guidance orchestration service error occurred, contact support.",
                    innerException: failedTripGuidanceOrchestrationServiceException);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            TripGuidanceOrchestrationServiceException actualTripGuidanceOrchestrationServiceException =
                await Assert.ThrowsAsync<TripGuidanceOrchestrationServiceException>(
                    retrieveLocationTask.AsTask);

            // then
            actualTripGuidanceOrchestrationServiceException.Should().BeEquivalentTo(
                expectedTripGuidanceOrchestrationServiceException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripGuidanceOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
