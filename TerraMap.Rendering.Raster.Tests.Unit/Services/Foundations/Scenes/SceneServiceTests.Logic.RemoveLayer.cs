// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveLayerByIdAsync()
        {
            // given
            MapLayer mapLayer = CreateRandomMapLayer(GetRandomString());
            string inputId = mapLayer.Id;
            SetupLayers(mapLayer);

            // when
            await this.sceneService.RemoveLayerByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyLayersRead();

            this.sceneBrokerMock.Verify(broker =>
                broker.DeleteLayerByIdAsync(inputId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
