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
        public async Task ShouldThrowDependencyValidationExceptionOnRerouteIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Trip someTrip = CreateTripOnRoute();

            var expectedTripPlanningOrchestrationDependencyValidationException =
                new TripPlanningOrchestrationDependencyValidationException(
                    message: "Trip planning orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> rerouteTripTask =
                this.tripPlanningOrchestrationService.RerouteTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyValidationException
                actualTripPlanningOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyValidationException>(
                    rerouteTripTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnRerouteIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Trip someTrip = CreateTripOnRoute();

            var expectedTripPlanningOrchestrationDependencyException =
                new TripPlanningOrchestrationDependencyException(
                    message: "Trip planning orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(It.IsAny<RouteRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> rerouteTripTask =
                this.tripPlanningOrchestrationService.RerouteTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    rerouteTripTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnRerouteIfTimeoutOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateTripOnRoute();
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
            ValueTask<Trip> rerouteTripTask =
                this.tripPlanningOrchestrationService.RerouteTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationDependencyException actualTripPlanningOrchestrationDependencyException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationDependencyException>(
                    rerouteTripTask.AsTask);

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
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRerouteAsync()
        {
            // given
            Trip someTrip = CreateTripOnRoute();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> rerouteTripTask =
                this.tripPlanningOrchestrationService.RerouteTripAsync(
                    someTrip,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                rerouteTripTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRerouteIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateTripOnRoute();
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
            ValueTask<Trip> rerouteTripTask =
                this.tripPlanningOrchestrationService.RerouteTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripPlanningOrchestrationServiceException actualTripPlanningOrchestrationServiceException =
                await Assert.ThrowsAsync<TripPlanningOrchestrationServiceException>(
                    rerouteTripTask.AsTask);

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
