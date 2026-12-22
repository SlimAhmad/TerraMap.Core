// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToTileRequestsAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> inputTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            // when
            await this.sceneService.ListenToTileRequestsAsync(
                inputTileRequestHandler,
                TestContext.Current.CancellationToken);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(inputTileRequestHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
