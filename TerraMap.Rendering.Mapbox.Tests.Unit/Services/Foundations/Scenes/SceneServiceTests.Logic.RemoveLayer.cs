// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveLayerByIdAsync()
        {
            // given
            MapLayer mapLayer = CreateRandomMapLayer(GetRandomString());
            string inputId = mapLayer.Id;
            SetupMapIsCreated();
            SetupLayers(mapLayer);

            // when
            await this.sceneService.RemoveLayerByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyLayersRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.DeleteLayerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
