// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStopTripByIdIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedMapboxTripOrchestrationDependencyValidationException =
                new MapboxTripOrchestrationDependencyValidationException(
                    message: "Mapbox trip orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.mapboxTripServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> stopTripTask =
                this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyValidationException
                actualMapboxTripOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyValidationException>(
                    stopTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyValidationException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStopTripByIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

            var expectedMapboxTripOrchestrationDependencyException =
                new MapboxTripOrchestrationDependencyException(
                    message: "Mapbox trip orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.mapboxTripServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> stopTripTask =
                this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyException actualMapboxTripOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyException>(
                    stopTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStopTripByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxTripOrchestrationServiceException =
                new FailedMapboxTripOrchestrationServiceException(
                    message: "Failed Mapbox trip orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxTripOrchestrationServiceException =
                new MapboxTripOrchestrationServiceException(
                    message: "Mapbox trip orchestration service error occurred, contact support.",
                    innerException: failedMapboxTripOrchestrationServiceException);

            this.mapboxTripServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> stopTripTask =
                this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationServiceException actualMapboxTripOrchestrationServiceException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationServiceException>(
                    stopTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationServiceException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStopTripByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxTripOrchestrationException =
                new TimeoutMapboxTripOrchestrationException(
                    message: "Failed Mapbox trip orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxTripOrchestrationDependencyException =
                new MapboxTripOrchestrationDependencyException(
                    message: "Mapbox trip orchestration dependency error occurred, contact support.",
                    innerException: timeoutMapboxTripOrchestrationException);

            this.mapboxTripServiceMock.Setup(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> stopTripTask =
                this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyException actualMapboxTripOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyException>(
                    stopTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StopTripByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStopTripByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationSession> stopTripTask =
                this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    someTripId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stopTripTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
