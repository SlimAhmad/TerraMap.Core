// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteAsync()
        {
            // given
            var inputMarkerRoute = new MarkerRoute();
            var routeProgress = new RouteProgress();
            routeProgress.Route = new MarkerRoute();

            this.routeProgressServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken))
                    .ReturnsAsync(routeProgress);

            // when
            await this.routeOrchestrationService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                TestContext.Current.CancellationToken);

            // then
            this.routeProgressServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeLayerServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(routeProgress.Route, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
