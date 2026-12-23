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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Coordinations.Trips
{
    public partial class TripCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnAdvanceByIdIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripCoordinationDependencyValidationException =
                new TripCoordinationDependencyValidationException(
                    message: "Trip coordination dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> advanceTripByIdTask =
                this.tripCoordinationService.AdvanceTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripCoordinationDependencyValidationException actualTripCoordinationDependencyValidationException =
                await Assert.ThrowsAsync<TripCoordinationDependencyValidationException>(
                    advanceTripByIdTask.AsTask);

            // then
            actualTripCoordinationDependencyValidationException.Should().BeEquivalentTo(
                expectedTripCoordinationDependencyValidationException);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripCoordinationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAdvanceByIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedTripCoordinationDependencyException =
                new TripCoordinationDependencyException(
                    message: "Trip coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> advanceTripByIdTask =
                this.tripCoordinationService.AdvanceTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripCoordinationDependencyException actualTripCoordinationDependencyException =
                await Assert.ThrowsAsync<TripCoordinationDependencyException>(
                    advanceTripByIdTask.AsTask);

            // then
            actualTripCoordinationDependencyException.Should().BeEquivalentTo(
                expectedTripCoordinationDependencyException);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripCoordinationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAdvanceByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTripCoordinationException =
                new TimeoutTripCoordinationException(
                    message: "Failed trip coordination timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTripCoordinationDependencyException =
                new TripCoordinationDependencyException(
                    message: "Trip coordination dependency error occurred, contact support.",
                    innerException: timeoutTripCoordinationException);

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> advanceTripByIdTask =
                this.tripCoordinationService.AdvanceTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripCoordinationDependencyException actualTripCoordinationDependencyException =
                await Assert.ThrowsAsync<TripCoordinationDependencyException>(
                    advanceTripByIdTask.AsTask);

            // then
            actualTripCoordinationDependencyException.Should().BeEquivalentTo(
                expectedTripCoordinationDependencyException);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripCoordinationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAdvanceByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> advanceTripByIdTask =
                this.tripCoordinationService.AdvanceTripByIdAsync(
                    someTripId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                advanceTripByIdTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAdvanceByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedTripCoordinationServiceException =
                new FailedTripCoordinationServiceException(
                    message: "Failed trip coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripCoordinationServiceException =
                new TripCoordinationServiceException(
                    message: "Trip coordination service error occurred, contact support.",
                    innerException: failedTripCoordinationServiceException);

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> advanceTripByIdTask =
                this.tripCoordinationService.AdvanceTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            TripCoordinationServiceException actualTripCoordinationServiceException =
                await Assert.ThrowsAsync<TripCoordinationServiceException>(
                    advanceTripByIdTask.AsTask);

            // then
            actualTripCoordinationServiceException.Should().BeEquivalentTo(
                expectedTripCoordinationServiceException);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripCoordinationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
