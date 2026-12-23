// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Fact]
        public async Task ShouldTrimRemainingRouteBeforeAnimatedMapDrawsItAsync()
        {
            // given
            RouteProgress inputRouteProgress = CreateRouteProgress();
            MarkerRoute markerRoute = inputRouteProgress.Route;
            var mockSequence = new MockSequence();

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ReturnsAsync(true);

            this.mapBrokerMock.InSequence(mockSequence).Setup(broker =>
                broker.UpdateRemainingRouteAsync(
                    MarkerId,
                    markerRoute.Coordinates,
                    TestContext.Current.CancellationToken))
                        .Returns(ValueTask.CompletedTask);

            this.mapBrokerMock.InSequence(mockSequence).Setup(broker =>
                broker.UpdateRemainingRouteStartAsync(
                    MarkerId,
                    inputRouteProgress.TravelledFraction,
                    TimeSpan.Zero,
                    TestContext.Current.CancellationToken))
                        .Returns(ValueTask.CompletedTask);

            this.mapBrokerMock.InSequence(mockSequence).Setup(broker =>
                broker.InsertOrUpdateRouteAsync(markerRoute, TestContext.Current.CancellationToken))
                    .Returns(ValueTask.CompletedTask);

            // when
            await this.routeLayerService.AddOrModifyRouteAsync(
                inputRouteProgress,
                TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateRemainingRouteAsync(
                    MarkerId,
                    markerRoute.Coordinates,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateRemainingRouteStartAsync(
                    MarkerId,
                    inputRouteProgress.TravelledFraction,
                    TimeSpan.Zero,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(markerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddOnlyRemainingRouteIfMapIsNotAnimatedAsync()
        {
            // given
            RouteProgress inputRouteProgress = CreateRouteProgress();
            var mockSequence = new MockSequence();

            this.mapBrokerMock.InSequence(mockSequence).Setup(broker =>
                broker.UpdateRemainingRouteAsync(
                    MarkerId,
                    It.Is(IsSecondHalfOfRoute()),
                    TestContext.Current.CancellationToken))
                        .Returns(ValueTask.CompletedTask);

            this.mapBrokerMock.InSequence(mockSequence).Setup(broker =>
                broker.InsertOrUpdateRouteAsync(inputRouteProgress.Route, TestContext.Current.CancellationToken))
                    .Returns(ValueTask.CompletedTask);

            // when
            await this.routeLayerService.AddOrModifyRouteAsync(
                inputRouteProgress,
                TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateRemainingRouteAsync(
                    MarkerId,
                    It.Is(IsSecondHalfOfRoute()),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(inputRouteProgress.Route, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
