// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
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

            this.mapboxBrokerMock.Verify(broker =>
                broker.DeleteSourceByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
