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
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAttributionsOfShownLayersAsync()
        {
            // given
            string providerAttribution = GetRandomString();
            string sourceAttribution = GetRandomString();

            var scene = new Scene
            {
                Sources = new Dictionary<string, SceneSource>
                {
                    ["provider"] = CreateSceneSource(attribution: null, providerAttribution),
                    ["source"] = CreateSceneSource(sourceAttribution, providerAttribution),
                    ["none"] = new SceneSource { Source = new MapSource() },
                    ["hidden"] = CreateSceneSource(GetRandomString(), providerAttribution)
                },
                Layers =
                [
                    new MapLayer { SourceId = "provider" },
                    new MapLayer { SourceId = "provider" },
                    new MapLayer { SourceId = "source" },
                    new MapLayer { SourceId = "none" }
                ]
            };

            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(scene);

            // when
            List<string> actualAttributions =
                await this.mapOrchestrationService.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

            // then
            actualAttributions.Should().Equal(providerAttribution, sourceAttribution);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveSceneAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static SceneSource CreateSceneSource(string attribution, string providerAttribution)
        {
            return new SceneSource
            {
                Source = new MapSource { Attribution = attribution },
                TileCapabilities = new TileCapabilities { Attribution = providerAttribution }
            };
        }
    }
}
