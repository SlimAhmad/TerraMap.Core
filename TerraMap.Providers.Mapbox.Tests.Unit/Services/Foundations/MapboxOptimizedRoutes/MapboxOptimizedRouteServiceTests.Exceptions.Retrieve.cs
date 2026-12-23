// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxOptimizedRoutes
{
    public partial class MapboxOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var mapboxTripResponse = new MapboxTripResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxOptimizedRouteException =
                new RejectedMapboxOptimizedRouteException(
                    message: "Mapbox optimized route request was rejected by the server: " +
                        $"InvalidInput {mapboxTripResponse.Message}");

            var expectedMapboxOptimizedRouteDependencyValidationException =
                new MapboxOptimizedRouteDependencyValidationException(
                    message: "Mapbox optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedMapboxOptimizedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTripResponse);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteDependencyValidationException actualMapboxOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var failedMapboxOptimizedRouteDependencyException =
                new FailedMapboxOptimizedRouteDependencyException(
                    message: "Failed Mapbox optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxOptimizedRouteDependencyException =
                new MapboxOptimizedRouteDependencyException(
                    message: "Mapbox optimized route dependency error occurred, contact support.",
                    innerException: failedMapboxOptimizedRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteDependencyException actualMapboxOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var failedMapboxOptimizedRouteDependencyException =
                new FailedMapboxOptimizedRouteDependencyException(
                    message: "Failed Mapbox optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxOptimizedRouteDependencyException =
                new MapboxOptimizedRouteDependencyException(
                    message: "Mapbox optimized route dependency error occurred, contact support.",
                    innerException: failedMapboxOptimizedRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteDependencyException actualMapboxOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxOptimizedRouteException =
                new TimeoutMapboxOptimizedRouteException(
                    message: "Failed Mapbox optimized route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxOptimizedRouteDependencyException =
                new MapboxOptimizedRouteDependencyException(
                    message: "Mapbox optimized route dependency error occurred, contact support.",
                    innerException: timeoutMapboxOptimizedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteDependencyException actualMapboxOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveOptimizedRouteTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxOptimizedRouteServiceException =
                new FailedMapboxOptimizedRouteServiceException(
                    message: "Failed Mapbox optimized route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxOptimizedRouteServiceException =
                new MapboxOptimizedRouteServiceException(
                    message: "Mapbox optimized route service error occurred, contact support.",
                    innerException: failedMapboxOptimizedRouteServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteServiceException actualMapboxOptimizedRouteServiceException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteServiceException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteServiceException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
