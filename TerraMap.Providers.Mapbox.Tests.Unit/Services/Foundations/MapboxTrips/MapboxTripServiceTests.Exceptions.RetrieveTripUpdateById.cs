// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveUpdateByIdIfMapboxCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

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
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveUpdateByIdIfMapboxFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            Guid someTripId = Guid.NewGuid();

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
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveUpdateByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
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
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripServiceException actualMapboxTripServiceException =
                await Assert.ThrowsAsync<MapboxTripServiceException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripServiceException.Should().BeEquivalentTo(
                expectedMapboxTripServiceException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveUpdateByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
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
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    TestContext.Current.CancellationToken);

            MapboxTripDependencyException actualMapboxTripDependencyException =
                await Assert.ThrowsAsync<MapboxTripDependencyException>(
                    retrieveTripUpdateTask.AsTask);

            // then
            actualMapboxTripDependencyException.Should().BeEquivalentTo(
                expectedMapboxTripDependencyException);

            this.mapboxTripBrokerMock.Verify(broker =>
                broker.GetTripProgressByIdAsync(someTripId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTripDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveUpdateByIdAsync()
        {
            // given
            Guid someTripId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapboxTripUpdate> retrieveTripUpdateTask =
                this.mapboxTripService.RetrieveTripUpdateByIdAsync(
                    someTripId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveTripUpdateTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
