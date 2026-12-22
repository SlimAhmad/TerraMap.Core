// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAttributionsOfStyleAndVisibleLayersAsync()
        {
            // given
            SceneSource providerSource = CreateAttributedSceneSource(attribution: null, "Provider");
            SceneSource ownSource = CreateAttributedSceneSource("Own", "Provider");
            SceneSource blankSource = CreateAttributedSceneSource(" ", "Provider");
            SceneSource hiddenSource = CreateAttributedSceneSource("Hidden", "Provider");
            MapLayer topLayer = CreateRandomMapLayer(providerSource.Source.Id);
            topLayer.Order = 2;
            MapLayer secondTopLayer = CreateRandomMapLayer(providerSource.Source.Id);
            secondTopLayer.Order = 3;
            MapLayer bottomLayer = CreateRandomMapLayer(ownSource.Source.Id);
            bottomLayer.Order = 1;
            MapLayer blankLayer = CreateRandomMapLayer(blankSource.Source.Id);
            MapLayer hiddenLayer = CreateRandomMapLayer(hiddenSource.Source.Id);
            hiddenLayer.IsVisible = false;
            SetupMapIsCreated();
            SetupSources(providerSource, ownSource, blankSource, hiddenSource);
            SetupLayers(topLayer, secondTopLayer, bottomLayer, blankLayer, hiddenLayer);

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectStyleAttributionsAsync())
                    .ReturnsAsync(["Style"]);

            // when
            List<string> actualAttributions =
                await this.sceneService.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

            // then
            actualAttributions.Should().Equal("Style", "Own", "Provider");
            VerifyMapIsCreatedRead();
            VerifySourcesRead();
            VerifyLayersRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.SelectStyleAttributionsAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static SceneSource CreateAttributedSceneSource(string attribution, string providerAttribution)
        {
            SceneSource sceneSource = CreateRandomSceneSource();
            sceneSource.Source.Attribution = attribution;
            sceneSource.TileCapabilities = new TileCapabilities();
            sceneSource.TileCapabilities.Attribution = providerAttribution;

            return sceneSource;
        }
    }
}
