// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Maps;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldModifyCameraAsync(bool isHeadingUp)
        {
            // given
            MarkerAnnotation followedMarker = CreateRandomMarker();
            List<MarkerAnnotation> inputMarkers = [CreateRandomMarker(), followedMarker];
            MarkerCamera markerCamera = CreateRandomMarkerCamera();
            markerCamera.MarkerId = followedMarker.Id;
            markerCamera.Pitch = GetRandomNumber();
            markerCamera.IsHeadingUp = isHeadingUp;

            var expectedMapCamera = new MapCamera
            {
                Center = followedMarker.Coordinate,
                Zoom = markerCamera.Zoom,
                Bearing = isHeadingUp ? followedMarker.Rotation.Value : 0,
                Pitch = markerCamera.Pitch
            };

            this.mapBrokerMock.Setup(broker => broker.SelectMarkerCameraAsync()).ReturnsAsync(markerCamera);

            // when
            await this.markerCameraService.ModifyCameraAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker => broker.SelectMarkerCameraAsync(), Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateCameraAsync(
                    It.Is(SameAs(expectedMapCamera)),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldKeepCameraIfNoMarkerIsFoundAsync(bool isFollowing)
        {
            // given
            List<MarkerAnnotation> inputMarkers = [CreateRandomMarker()];
            MarkerCamera markerCamera = isFollowing ? CreateRandomMarkerCamera() : null;
            this.mapBrokerMock.Setup(broker => broker.SelectMarkerCameraAsync()).ReturnsAsync(markerCamera);

            // when
            await this.markerCameraService.ModifyCameraAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker => broker.SelectMarkerCameraAsync(), Times.Once);
            VerifyNoOtherCalls();
        }
    }
}
