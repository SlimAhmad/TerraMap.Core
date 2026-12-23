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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRoutes
{
    public partial class MapboxRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var mapboxRouteResponse = new MapboxRouteResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxRouteException =
                new RejectedMapboxRouteException(
                    message: "Mapbox route request was rejected by the server: " +
                        $"InvalidInput {mapboxRouteResponse.Message}");

            var expectedMapboxRouteDependencyValidationException =
                new MapboxRouteDependencyValidationException(
                    message: "Mapbox route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxRouteResponse);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteDependencyValidationException actualMapboxRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxRouteDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var failedMapboxRouteDependencyException =
                new FailedMapboxRouteDependencyException(
                    message: "Failed Mapbox route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxRouteDependencyException =
                new MapboxRouteDependencyException(
                    message: "Mapbox route dependency error occurred, contact support.",
                    innerException: failedMapboxRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteDependencyException actualMapboxRouteDependencyException =
                await Assert.ThrowsAsync<MapboxRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var failedMapboxRouteDependencyException =
                new FailedMapboxRouteDependencyException(
                    message: "Failed Mapbox route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxRouteDependencyException =
                new MapboxRouteDependencyException(
                    message: "Mapbox route dependency error occurred, contact support.",
                    innerException: failedMapboxRouteDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteDependencyException actualMapboxRouteDependencyException =
                await Assert.ThrowsAsync<MapboxRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxRouteException =
                new TimeoutMapboxRouteException(
                    message: "Failed Mapbox route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxRouteDependencyException =
                new MapboxRouteDependencyException(
                    message: "Mapbox route dependency error occurred, contact support.",
                    innerException: timeoutMapboxRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteDependencyException actualMapboxRouteDependencyException =
                await Assert.ThrowsAsync<MapboxRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(someRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxRouteServiceException =
                new FailedMapboxRouteServiceException(
                    message: "Failed Mapbox route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxRouteServiceException =
                new MapboxRouteServiceException(
                    message: "Mapbox route service error occurred, contact support.",
                    innerException: failedMapboxRouteServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteServiceException actualMapboxRouteServiceException =
                await Assert.ThrowsAsync<MapboxRouteServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteServiceException.Should().BeEquivalentTo(
                expectedMapboxRouteServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<RouteVehicle>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
