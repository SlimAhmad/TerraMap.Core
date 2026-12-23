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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxMatchedRoutes
{
    public partial class MapboxMatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var mapboxMatchResponse = new MapboxMatchResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxMatchedRouteException =
                new RejectedMapboxMatchedRouteException(
                    message: "Mapbox matched route request was rejected by the server: " +
                        $"InvalidInput {mapboxMatchResponse.Message}");

            var expectedMapboxMatchedRouteDependencyValidationException =
                new MapboxMatchedRouteDependencyValidationException(
                    message: "Mapbox matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxMatchedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxMatchResponse);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteDependencyValidationException actualMapboxMatchedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxMatchedRouteDependencyValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var failedMapboxMatchedRouteDependencyException =
                new FailedMapboxMatchedRouteDependencyException(
                    message: "Failed Mapbox matched route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxMatchedRouteDependencyException =
                new MapboxMatchedRouteDependencyException(
                    message: "Mapbox matched route dependency error occurred, contact support.",
                    innerException: failedMapboxMatchedRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteDependencyException actualMapboxMatchedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var failedMapboxMatchedRouteDependencyException =
                new FailedMapboxMatchedRouteDependencyException(
                    message: "Failed Mapbox matched route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxMatchedRouteDependencyException =
                new MapboxMatchedRouteDependencyException(
                    message: "Mapbox matched route dependency error occurred, contact support.",
                    innerException: failedMapboxMatchedRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteDependencyException actualMapboxMatchedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxMatchedRouteException =
                new TimeoutMapboxMatchedRouteException(
                    message: "Failed Mapbox matched route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxMatchedRouteDependencyException =
                new MapboxMatchedRouteDependencyException(
                    message: "Mapbox matched route dependency error occurred, contact support.",
                    innerException: timeoutMapboxMatchedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteDependencyException actualMapboxMatchedRouteDependencyException =
                await Assert.ThrowsAsync<MapboxMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveMatchedRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxMatchedRouteServiceException =
                new FailedMapboxMatchedRouteServiceException(
                    message: "Failed Mapbox matched route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxMatchedRouteServiceException =
                new MapboxMatchedRouteServiceException(
                    message: "Mapbox matched route service error occurred, contact support.",
                    innerException: failedMapboxMatchedRouteServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteServiceException actualMapboxMatchedRouteServiceException =
                await Assert.ThrowsAsync<MapboxMatchedRouteServiceException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteServiceException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
