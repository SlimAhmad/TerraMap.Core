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
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStartTripIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();

            var expectedMapboxTripOrchestrationDependencyValidationException =
                new MapboxTripOrchestrationDependencyValidationException(
                    message: "Mapbox trip orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.mapboxTripServiceMock.Setup(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripOrchestrationService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyValidationException
                actualMapboxTripOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyValidationException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyValidationException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartTripIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();

            var expectedMapboxTripOrchestrationDependencyException =
                new MapboxTripOrchestrationDependencyException(
                    message: "Mapbox trip orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.mapboxTripServiceMock.Setup(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripOrchestrationService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyException actualMapboxTripOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartTripIfServiceErrorOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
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
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripOrchestrationService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationServiceException actualMapboxTripOrchestrationServiceException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationServiceException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationServiceException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStartTripIfTimeoutOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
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
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripOrchestrationService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripOrchestrationDependencyException actualMapboxTripOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapboxTripOrchestrationDependencyException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripOrchestrationDependencyException);

            this.mapboxTripServiceMock.Verify(service =>
                service.StartTripAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStartTripAsync()
        {
            // given
            NavigationRequest someNavigationRequest = new Filler<NavigationRequest>().Create();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripOrchestrationService.StartTripAsync(
                    someNavigationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                startTripTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
