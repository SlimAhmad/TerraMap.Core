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
        [InlineData(20, 370, 30)]
        [InlineData(20, -50, 330)]
        public async Task ShouldModifyCameraByRotationAsync(
            double currentBearing,
            double inputBearingDelta,
            double expectedBearing)
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState currentMapState = CreateRandomMapState();
            currentMapState.Camera.Bearing = currentBearing;
            double turnedBearing = currentBearing + inputBearingDelta;
            Coordinate turnedCenter = CreateRandomCoordinate();
            SetupMapState(currentMapState);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTurnedCenterAsync(currentMapState, inputPoint, turnedBearing))
                    .ReturnsAsync(turnedCenter);

            var expectedMapCamera = new MapCamera
            {
                Center = turnedCenter,
                Zoom = currentMapState.Camera.Zoom,
                Bearing = expectedBearing
            };

            var expectedMapState = new MapState
            {
                Camera = expectedMapCamera,
                Padding = currentMapState.Padding,
                Viewport = currentMapState.Viewport,
                Constraints = currentMapState.Constraints
            };

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByRotationAsync(
                inputPoint,
                inputBearingDelta,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeEquivalentTo(expectedMapCamera);
            VerifyMapStateRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetTurnedCenterAsync(currentMapState, inputPoint, turnedBearing),
                    Times.Once);

            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }
    }
}
