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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnStartIfMapboxCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateNavigationRequest();

            var failedMapboxTripDependencyException =
                new FailedMapboxTripDependencyException(
                    message: "Failed Mapbox trip dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxTripDependencyException =
                new MapboxTripDependencyException(
                    message: "Mapbox trip dependency error occurred, contact support.",
                    innerException: failedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartIfMapboxFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateNavigationRequest();

            var failedMapboxTripDependencyException =
                new FailedMapboxTripDependencyException(
                    message: "Failed Mapbox trip dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxTripDependencyException =
                new MapboxTripDependencyException(
                    message: "Mapbox trip dependency error occurred, contact support.",
                    innerException: failedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartIfServiceErrorOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateNavigationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxTripServiceException =
                new FailedMapboxTripServiceException(
                    message: "Failed Mapbox trip service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxTripServiceException =
                new MapboxTripServiceException(
                    message: "Mapbox trip service error occurred, contact support.",
                    innerException: failedMapboxTripServiceException);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripServiceException actualMapboxTripServiceException =
                await Assert.ThrowsAsync<MapboxTripServiceException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripServiceException.Should().BeEquivalentTo(
                expectedMapboxTripServiceException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStartIfTimeoutOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateNavigationRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxTripException =
                new TimeoutMapboxTripException(
                    message: "Failed Mapbox trip timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxTripDependencyException =
                new MapboxTripDependencyException(
                    message: "Mapbox trip dependency error occurred, contact support.",
                    innerException: timeoutMapboxTripException);

            this.mapboxTripBrokerMock.Setup(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    startTripTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.StartTripAsync(It.IsAny<MapboxTrip>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStartAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateNavigationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationSession> startTripTask =
                this.mapboxTripService.StartTripAsync(
                    someNavigationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                startTripTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
