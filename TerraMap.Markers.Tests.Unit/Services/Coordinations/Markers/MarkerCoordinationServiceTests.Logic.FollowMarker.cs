// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldFollowMarkerAsync()
        {
            // given
            var inputMarkerCamera = new MarkerCamera();
            Action inputGestureHandler = () => { };

            // when
            await this.markerCoordinationService.FollowMarkerAsync(
                inputMarkerCamera,
                inputGestureHandler,
                TestContext.Current.CancellationToken);

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.FollowMarkerAsync(
                    inputMarkerCamera,
                    inputGestureHandler,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
