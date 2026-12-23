// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteFromWhereItsMarkerIsAsync()
        {
            // given
            var inputMarkerRoute = new MarkerRoute();
            MarkerFrame markerFrame = CreateMarkerFrame(isMoving: true);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);

            // when
            await this.markerCoordinationService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                TestContext.Current.CancellationToken);

            // then
            this.routeOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeOrchestrationServiceMock.Verify(service =>
                service.ModifyRoutesAsync(markerFrame.Markers, TimeSpan.Zero, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
