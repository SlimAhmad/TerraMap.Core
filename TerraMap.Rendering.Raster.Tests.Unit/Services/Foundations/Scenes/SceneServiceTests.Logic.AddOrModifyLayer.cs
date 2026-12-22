// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyLayerAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer inputMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);

            inputMapLayer.StyleProperties = new Dictionary<string, object>
            {
                [MapStyleProperties.LineColor] = "#FF0000",
                [MapStyleProperties.LineWidth] = 3
            };

            SetupSources(sceneSource);

            // when
            await this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            // then
            VerifySourcesRead();

            this.sceneBrokerMock.Verify(broker =>
                broker.UpsertLayerAsync(inputMapLayer),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
