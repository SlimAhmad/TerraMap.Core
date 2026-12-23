// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [InlineData(1, 6)]
        [InlineData(-2, 3)]
        [InlineData(50, 20)]
        public async Task ShouldModifyCameraByZoomAsync(double inputZoomDelta, double expectedZoom)
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState currentMapState = CreateRandomMapState();
            currentMapState.Camera.Zoom = 5;
            Coordinate zoomedCenter = CreateRandomCoordinate();
            SetupMapState(currentMapState);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetZoomedCenterAsync(currentMapState, inputPoint, expectedZoom))
                    .ReturnsAsync(zoomedCenter);

            var expectedMapCamera = new MapCamera
            {
                Center = zoomedCenter,
                Zoom = expectedZoom,
                Bearing = currentMapState.Camera.Bearing
            };

            var expectedMapState = new MapState
            {
                Camera = expectedMapCamera,
                Padding = currentMapState.Padding,
                Viewport = currentMapState.Viewport,
                Constraints = currentMapState.Constraints
            };

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByZoomAsync(
                inputPoint,
                inputZoomDelta,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeEquivalentTo(expectedMapCamera);
            VerifyMapStateRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetZoomedCenterAsync(currentMapState, inputPoint, expectedZoom),
                    Times.Once);

            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }
    }
}
