// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddStateAsync()
        {
            // given
            MapState inputMapState = CreateRandomMapState();

            // when
            await this.sceneService.AddStateAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            VerifyMapStateUpdate(inputMapState);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddStateWithCameraInsideConstraintsAsync()
        {
            // given
            MapState inputMapState = CreateRandomMapState();
            inputMapState.Camera.Zoom = 25;

            inputMapState.Constraints.Bounds = new CoordinateBounds
            {
                South = 20,
                West = 30,
                North = 40,
                East = 50
            };

            var expectedMapState = new MapState
            {
                Camera = new MapCamera
                {
                    Center = new Coordinate { Latitude = 20, Longitude = 30 },
                    Zoom = 20,
                    Bearing = inputMapState.Camera.Bearing
                },
                Padding = inputMapState.Padding,
                Viewport = inputMapState.Viewport,
                Constraints = inputMapState.Constraints
            };

            // when
            await this.sceneService.AddStateAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }
    }
}
