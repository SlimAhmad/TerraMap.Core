// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveSourceByIdAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string inputId = sceneSource.Source.Id;
            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(CreateRandomMapLayer(GetRandomString()));

            // when
            await this.sceneService.RemoveSourceByIdAsync(inputId, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();
            VerifyLayersRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteSourceByIdAsync(inputId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
