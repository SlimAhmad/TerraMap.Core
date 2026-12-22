// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyViewportAsync()
        {
            // given
            MapState currentMapState = CreateRandomMapState();
            MapViewport inputMapViewport = CreateRandomMapViewport();
            SetupMapState(currentMapState);

            var expectedMapState = new MapState
            {
                Camera = currentMapState.Camera,
                Padding = currentMapState.Padding,
                Viewport = inputMapViewport,
                Constraints = currentMapState.Constraints
            };

            // when
            await this.sceneService.ModifyViewportAsync(inputMapViewport, TestContext.Current.CancellationToken);

            // then
            VerifyMapStateRead();
            VerifyMapStateUpdate(expectedMapState);
            VerifyNoOtherCalls();
        }
    }
}
