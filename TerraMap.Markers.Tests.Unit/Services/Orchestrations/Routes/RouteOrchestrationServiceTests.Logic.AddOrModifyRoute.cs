// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteWithProgressOfItsMarkerAsync()
        {
            // given
            var inputMarkerRoute = new MarkerRoute();
            inputMarkerRoute.MarkerId = "car";
            var marker = new MarkerAnnotation();
            marker.Id = "car";
            var otherMarker = new MarkerAnnotation();
            otherMarker.Id = "other-car";
            List<MarkerAnnotation> inputMarkers = [otherMarker, marker];
            var newRouteProgress = new RouteProgress();
            var currentRouteProgress = new RouteProgress();

            this.routeProgressServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken))
                    .ReturnsAsync(newRouteProgress);

            this.routeProgressServiceMock.Setup(service =>
                service.ModifyRouteProgressesAsync(
                    It.Is<List<MarkerAnnotation>>(markers => markers.Single() == marker),
                    TestContext.Current.CancellationToken))
                        .ReturnsAsync([currentRouteProgress]);

            // when
            await this.routeOrchestrationService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            VerifyRouteAdded(inputMarkerRoute, currentRouteProgress);
        }

        [Fact]
        public async Task ShouldAddOrModifyRouteFromItsStartIfItsMarkerHasNotTravelledAsync()
        {
            // given
            var inputMarkerRoute = new MarkerRoute();
            List<MarkerAnnotation> noMarkers = [];
            var newRouteProgress = new RouteProgress();

            this.routeProgressServiceMock.Setup(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken))
                    .ReturnsAsync(newRouteProgress);

            this.routeProgressServiceMock.Setup(service =>
                service.ModifyRouteProgressesAsync(
                    It.IsAny<List<MarkerAnnotation>>(),
                    TestContext.Current.CancellationToken))
                        .ReturnsAsync([]);

            // when
            await this.routeOrchestrationService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                noMarkers,
                TestContext.Current.CancellationToken);

            // then
            VerifyRouteAdded(inputMarkerRoute, newRouteProgress);
        }

        private void VerifyRouteAdded(MarkerRoute markerRoute, RouteProgress routeProgress)
        {
            this.routeProgressServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(markerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeProgressServiceMock.Verify(service =>
                service.ModifyRouteProgressesAsync(
                    It.IsAny<List<MarkerAnnotation>>(),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.routeLayerServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(routeProgress, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
