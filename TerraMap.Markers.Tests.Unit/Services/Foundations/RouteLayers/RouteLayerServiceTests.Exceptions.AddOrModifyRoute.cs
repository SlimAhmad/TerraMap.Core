// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyRouteIfCancellationRequestedAsync()
        {
            // given
            MarkerRoute someMarkerRoute = CreateMarkerRoute();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.routeLayerService.AddOrModifyRouteAsync(someMarkerRoute, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyRouteIfTimeoutOccursAndLogItAsync()
        {
            // given
            MarkerRoute someMarkerRoute = CreateMarkerRoute();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.mapBrokerMock.Setup(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutRouteLayerException =
                new TimeoutRouteLayerException(
                    message: "Failed route layer timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteLayerDependencyException =
                new RouteLayerDependencyException(
                    message: "Route layer dependency error occurred, contact support.",
                    innerException: timeoutRouteLayerException);

            // when
            ValueTask actualTask =
                this.routeLayerService.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            RouteLayerDependencyException actualRouteLayerDependencyException =
                await Assert.ThrowsAsync<RouteLayerDependencyException>(actualTask.AsTask);

            // then
            actualRouteLayerDependencyException.Should().BeEquivalentTo(
                expectedRouteLayerDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteLayerDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyRouteIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MarkerRoute someMarkerRoute = CreateMarkerRoute();
            var serviceException = new Exception(GetRandomString());

            this.mapBrokerMock.Setup(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedRouteLayerServiceException =
                new FailedRouteLayerServiceException(
                    message: "Failed route layer service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteLayerServiceException =
                new RouteLayerServiceException(
                    message: "Route layer service error occurred, contact support.",
                    innerException: failedRouteLayerServiceException);

            // when
            ValueTask actualTask =
                this.routeLayerService.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            RouteLayerServiceException actualRouteLayerServiceException =
                await Assert.ThrowsAsync<RouteLayerServiceException>(actualTask.AsTask);

            // then
            actualRouteLayerServiceException.Should().BeEquivalentTo(
                expectedRouteLayerServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteLayerServiceException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddOrModifyRouteIfMapRefusesAndLogItAsync()
        {
            // given
            MarkerRoute someMarkerRoute = CreateMarkerRoute();
            var rendererException = new RendererValidationException();

            this.mapBrokerMock.Setup(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(rendererException);

            var invalidRouteLayerDependencyException =
                new InvalidRouteLayerDependencyException(
                    message: "The map refused the route, fix the errors and try again.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedRouteLayerDependencyValidationException =
                new RouteLayerDependencyValidationException(
                    message: "Route layer dependency validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteLayerDependencyException);

            // when
            ValueTask actualTask =
                this.routeLayerService.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            RouteLayerDependencyValidationException actualRouteLayerDependencyValidationException =
                await Assert.ThrowsAsync<RouteLayerDependencyValidationException>(actualTask.AsTask);

            // then
            actualRouteLayerDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteLayerDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteLayerDependencyValidationException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(RendererDependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyRouteIfMapFailsAndLogItAsync(
            Exception rendererException)
        {
            // given
            MarkerRoute someMarkerRoute = CreateMarkerRoute();

            this.mapBrokerMock.Setup(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(rendererException);

            var failedRouteLayerDependencyException =
                new FailedRouteLayerDependencyException(
                    message: "Failed route layer dependency error occurred, contact support.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedRouteLayerDependencyException =
                new RouteLayerDependencyException(
                    message: "Route layer dependency error occurred, contact support.",
                    innerException: failedRouteLayerDependencyException);

            // when
            ValueTask actualTask =
                this.routeLayerService.AddOrModifyRouteAsync(someMarkerRoute, TestContext.Current.CancellationToken);

            RouteLayerDependencyException actualRouteLayerDependencyException =
                await Assert.ThrowsAsync<RouteLayerDependencyException>(actualTask.AsTask);

            // then
            actualRouteLayerDependencyException.Should().BeEquivalentTo(
                expectedRouteLayerDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteLayerDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(someMarkerRoute, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
