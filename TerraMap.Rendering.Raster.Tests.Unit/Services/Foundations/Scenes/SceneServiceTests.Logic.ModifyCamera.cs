// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraAsync()
        {
            // given
            MapState currentMapState = CreateRandomMapState();
            MapCamera inputMapCamera = CreateRandomMapCamera();
            var jumpTransition = new CameraTransition();
            SetupMapState(currentMapState);

            var expectedMapCamera = new MapCamera
            {
                Center = inputMapCamera.Center,
                Zoom = inputMapCamera.Zoom,
                Bearing = inputMapCamera.Bearing
            };

            var expectedMapState = new MapState
            {
                Camera = expectedMapCamera,
                Padding = currentMapState.Padding,
                Viewport = currentMapState.Viewport,
                Constraints = currentMapState.Constraints
            };

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraAsync(
                inputMapCamera,
                jumpTransition,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeEquivalentTo(expectedMapCamera);
            VerifyMapStateRead();
            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyCameraWithinDefaultLimitsIfConstraintsAreNullAsync()
        {
            // given
            MapState currentMapState = CreateRandomMapState();
            currentMapState.Constraints = null;
            MapCamera inputMapCamera = CreateRandomMapCamera();
            inputMapCamera.Center.Latitude = 90;
            inputMapCamera.Zoom = 40;
            SetupMapState(currentMapState);

            var expectedMapCamera = new MapCamera
            {
                Center = new Coordinate
                {
                    Latitude = 85.0511287798066,
                    Longitude = inputMapCamera.Center.Longitude
                },
                Zoom = 22,
                Bearing = inputMapCamera.Bearing
            };

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraAsync(
                inputMapCamera,
                cameraTransition: null,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeEquivalentTo(expectedMapCamera);
        }

        [Theory]
        [InlineData(-30, 330)]
        [InlineData(360, 0)]
        [InlineData(765, 45)]
        public async Task ShouldModifyCameraWithBearingWithinOneTurnAsync(double inputBearing, double expectedBearing)
        {
            // given
            SetupMapState(CreateRandomMapState());
            MapCamera inputMapCamera = CreateRandomMapCamera();
            inputMapCamera.Bearing = inputBearing;

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraAsync(
                inputMapCamera,
                cameraTransition: null,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Bearing.Should().Be(expectedBearing);
        }
    }
}
