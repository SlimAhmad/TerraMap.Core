// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldFollowMarkerAsync(bool isAnimated)
        {
            // given
            var inputMarkerCamera = new MarkerCamera();
            Action inputGestureHandler = () => { };
            MarkerFrame currentMarkerFrame = CreateRandomMarkerFrame(isMoving: false);
            Times expectedModifyTimes = isAnimated ? Times.Never() : Times.Once();
            SetupIsAnimated(isAnimated);
            SetupCurrentMarkerFrame(currentMarkerFrame);

            // when
            await this.markerOrchestrationService.FollowMarkerAsync(
                inputMarkerCamera,
                inputGestureHandler,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsAnimatedRead();

            this.markerCameraServiceMock.Verify(service =>
                service.FollowMarkerAsync(
                    inputMarkerCamera,
                    inputGestureHandler,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.markerMovementServiceMock.Verify(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken),
                    expectedModifyTimes);

            this.markerCameraServiceMock.Verify(service =>
                service.ModifyCameraAsync(currentMarkerFrame.Markers, TestContext.Current.CancellationToken),
                    expectedModifyTimes);

            VerifyNoOtherCalls();
        }
    }
}
