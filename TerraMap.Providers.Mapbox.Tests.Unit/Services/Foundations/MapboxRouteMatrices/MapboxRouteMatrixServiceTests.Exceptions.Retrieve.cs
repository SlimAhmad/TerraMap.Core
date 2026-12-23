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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRouteMatrices
{
    public partial class MapboxRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var mapboxTableResponse = new MapboxTableResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxRouteMatrixException =
                new RejectedMapboxRouteMatrixException(
                    message: "Mapbox route matrix request was rejected by the server: " +
                        $"InvalidInput {mapboxTableResponse.Message}");

            var expectedMapboxRouteMatrixDependencyValidationException =
                new MapboxRouteMatrixDependencyValidationException(
                    message: "Mapbox route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxRouteMatrixException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTableResponse);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixDependencyValidationException actualMapboxRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<MapboxRouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedMapboxRouteMatrixDependencyException =
                new FailedMapboxRouteMatrixDependencyException(
                    message: "Failed Mapbox route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxRouteMatrixDependencyException =
                new MapboxRouteMatrixDependencyException(
                    message: "Mapbox route matrix dependency error occurred, contact support.",
                    innerException: failedMapboxRouteMatrixDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixDependencyException actualMapboxRouteMatrixDependencyException =
                await Assert.ThrowsAsync<MapboxRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedMapboxRouteMatrixDependencyException =
                new FailedMapboxRouteMatrixDependencyException(
                    message: "Failed Mapbox route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxRouteMatrixDependencyException =
                new MapboxRouteMatrixDependencyException(
                    message: "Mapbox route matrix dependency error occurred, contact support.",
                    innerException: failedMapboxRouteMatrixDependencyException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixDependencyException actualMapboxRouteMatrixDependencyException =
                await Assert.ThrowsAsync<MapboxRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxRouteMatrixException =
                new TimeoutMapboxRouteMatrixException(
                    message: "Failed Mapbox route matrix timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxRouteMatrixDependencyException =
                new MapboxRouteMatrixDependencyException(
                    message: "Mapbox route matrix dependency error occurred, contact support.",
                    innerException: timeoutMapboxRouteMatrixException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixDependencyException actualMapboxRouteMatrixDependencyException =
                await Assert.ThrowsAsync<MapboxRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixDependencyException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRouteMatrixTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxRouteMatrixServiceException =
                new FailedMapboxRouteMatrixServiceException(
                    message: "Failed Mapbox route matrix service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxRouteMatrixServiceException =
                new MapboxRouteMatrixServiceException(
                    message: "Mapbox route matrix service error occurred, contact support.",
                    innerException: failedMapboxRouteMatrixServiceException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixServiceException actualMapboxRouteMatrixServiceException =
                await Assert.ThrowsAsync<MapboxRouteMatrixServiceException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixServiceException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixServiceException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
