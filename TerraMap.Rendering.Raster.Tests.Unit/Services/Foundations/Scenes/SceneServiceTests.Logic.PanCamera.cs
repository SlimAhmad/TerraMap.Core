// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraByPanAsync()
        {
            // given
            double inputDeltaX = GetRandomNumber();
            double inputDeltaY = GetRandomNumber();
            MapState currentMapState = CreateRandomMapState();
            Coordinate pannedCenter = CreateRandomCoordinate();
            SetupMapState(currentMapState);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetPannedCenterAsync(currentMapState, inputDeltaX, inputDeltaY))
                    .ReturnsAsync(pannedCenter);

            var expectedMapCamera = new MapCamera
            {
                Center = pannedCenter,
                Zoom = currentMapState.Camera.Zoom,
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
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByPanAsync(
                inputDeltaX,
                inputDeltaY,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeEquivalentTo(expectedMapCamera);
            VerifyMapStateRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetPannedCenterAsync(currentMapState, inputDeltaX, inputDeltaY),
                    Times.Once);

            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }
    }
}
