// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveSourceByIdAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string inputId = sceneSource.Source.Id;
            SetupSources(sceneSource);
            SetupLayers(CreateRandomMapLayer(GetRandomString()));

            // when
            await this.sceneService.RemoveSourceByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifySourcesRead();
            VerifyLayersRead();

            this.sceneBrokerMock.Verify(broker =>
                broker.DeleteSourceByIdAsync(inputId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
