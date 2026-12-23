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
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Trip someTrip = CreateRandomTrip();

            var expectedTripPlanningOrchestrationDependencyValidationException =
                new TripPlanningOrchestrationDependencyValidationException(
                    message: "Trip planning orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripPlanningOrchestrationService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyValidationException
                actualTripPlanningOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyValidationException>(
                    startTripTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyValidationException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Trip someTrip = CreateRandomTrip();

            var expectedTripPlanningOrchestrationDependencyException =
                new TripPlanningOrchestrationDependencyException(
                    message: "Trip planning orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripPlanningOrchestrationService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    startTripTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStartIfTimeoutOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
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

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripPlanningOrchestrationService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    startTripTask.AsTask);

            // then
            actualTripPlanningOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationDependencyException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStartAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> startTripTask =
                this.tripPlanningOrchestrationService.StartTripAsync(
                    someTrip,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                startTripTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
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

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripPlanningOrchestrationService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationServiceException actualTripPlanningOrchestrationServiceException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationServiceException>(
                    startTripTask.AsTask);

            // then
            actualTripPlanningOrchestrationServiceException.Should().BeEquivalentTo(
                expectedTripPlanningOrchestrationServiceException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripPlanningOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
