// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Theory]
        [InlineData(true, "rotation")]
        [InlineData(false, null)]
        public async Task ShouldLetAnimatedMapFollowMarkerAsync(bool isHeadingUp, string expectedPropertyName)
        {
            // given
            MarkerCamera inputMarkerCamera = CreateRandomMarkerCamera();
            inputMarkerCamera.Pitch = GetRandomNumber();
            inputMarkerCamera.IsHeadingUp = isHeadingUp;
            Action inputGestureHandler = () => { };
            SetupIsPitchSupported(isPitchSupported: true);
            SetupIsAnimated(isAnimated: true);

            var expectedFeatureCamera = new FeatureCamera
            {
                Zoom = inputMarkerCamera.Zoom,
                Pitch = inputMarkerCamera.Pitch,
                BearingPropertyName = expectedPropertyName
            };

            // when
            await this.markerCameraService.FollowMarkerAsync(
                inputMarkerCamera,
                inputGestureHandler,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsPitchSupportedRead();
            VerifyMarkerIsFollowed(inputMarkerCamera, inputGestureHandler);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateFollowedFeatureAsync(
                    inputMarkerCamera.MarkerId,
                    It.Is(SameAs(expectedFeatureCamera)),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldOnlyKeepMarkerCameraIfMapIsNotAnimatedAsync()
        {
            // given
            MarkerCamera inputMarkerCamera = CreateRandomMarkerCamera();
            Action inputGestureHandler = () => { };
            SetupIsAnimated(isAnimated: false);

            // when
            await this.markerCameraService.FollowMarkerAsync(
                inputMarkerCamera,
                inputGestureHandler,
                TestContext.Current.CancellationToken);

            // then
            VerifyMarkerIsFollowed(inputMarkerCamera, inputGestureHandler);
            VerifyNoOtherCalls();
        }

        private void VerifyMarkerIsFollowed(MarkerCamera markerCamera, Action gestureHandler)
        {
            this.mapBrokerMock.Verify(broker => broker.UpdateMarkerCameraAsync(markerCamera), Times.Once);
            this.mapBrokerMock.Verify(broker => broker.UpdateGestureHandlerAsync(gestureHandler), Times.Once);
            VerifyIsAnimatedRead();
        }
    }
}
