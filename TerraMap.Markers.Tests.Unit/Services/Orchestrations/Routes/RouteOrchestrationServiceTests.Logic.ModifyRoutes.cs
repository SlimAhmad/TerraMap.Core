// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyRoutesThatHaveProgressAsync()
        {
            // given
            var inputMarkers = new List<MarkerAnnotation>();
            TimeSpan inputMovementDuration = TimeSpan.FromSeconds(2);
            List<RouteProgress> routeProgresses = [new RouteProgress(), new RouteProgress()];

            this.routeProgressServiceMock.Setup(service =>
                service.ModifyRouteProgressesAsync(inputMarkers, TestContext.Current.CancellationToken))
                    .ReturnsAsync(routeProgresses);

            // when
            await this.routeOrchestrationService.ModifyRoutesAsync(
                inputMarkers,
                inputMovementDuration,
                TestContext.Current.CancellationToken);

            // then
            this.routeProgressServiceMock.Verify(service =>
                service.ModifyRouteProgressesAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            foreach (RouteProgress routeProgress in routeProgresses)
            {
                this.routeLayerServiceMock.Verify(service =>
                    service.ModifyRouteProgressAsync(
                        routeProgress,
                        inputMovementDuration,
                        TestContext.Current.CancellationToken),
                            Times.Once);
            }

            VerifyNoOtherCalls();
        }
    }
}
