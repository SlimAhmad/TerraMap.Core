// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Fact]
        public async Task ShouldLetAnimatedMapMoveStartOfRemainingRouteAsync()
        {
            // given
            RouteProgress inputRouteProgress = CreateRouteProgress();
            TimeSpan inputMovementDuration = TimeSpan.FromSeconds(2);
            SetupIsRouteCreated(isRouteCreated: true);

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ReturnsAsync(true);

            // when
            await this.routeLayerService.ModifyRouteProgressAsync(
                inputRouteProgress,
                inputMovementDuration,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsRouteCreatedRead();
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateRemainingRouteStartAsync(
                    MarkerId,
                    inputRouteProgress.TravelledFraction,
                    inputMovementDuration,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDrawRemainingRouteIfMapIsNotAnimatedAsync()
        {
            // given
            RouteProgress inputRouteProgress = CreateRouteProgress();
            SetupIsRouteCreated(isRouteCreated: true);

            // when
            await this.routeLayerService.ModifyRouteProgressAsync(
                inputRouteProgress,
                TimeSpan.Zero,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsRouteCreatedRead();
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateRemainingRouteAsync(
                    MarkerId,
                    It.Is(IsSecondHalfOfRoute()),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotModifyRouteThatIsNotOnMapAsync()
        {
            // given
            RouteProgress inputRouteProgress = CreateRouteProgress();
            SetupIsRouteCreated(isRouteCreated: false);

            // when
            await this.routeLayerService.ModifyRouteProgressAsync(
                inputRouteProgress,
                TimeSpan.Zero,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsRouteCreatedRead();
            VerifyNoOtherCalls();
        }
    }
}
