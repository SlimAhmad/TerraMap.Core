// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleAsync()
        {
            // given
            SceneStyle inputSceneStyle = CreateRandomSceneStyle();
            SetupSources();

            // when
            await this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            // then
            VerifySourcesRead();

            this.sceneBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static SceneStyle CreateRandomSceneStyle()
        {
            return new SceneStyle
            {
                Style = new MapStyle
                {
                    Id = GetRandomString(),
                    Name = GetRandomString(),
                    TileSourceId = GetRandomString()
                },

                TileCapabilities = new TileCapabilities()
            };
        }
    }
}
