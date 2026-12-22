// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSceneWithShownLayersInOrderAsync()
        {
            // given
            MapState mapState = CreateRandomMapState();
            mapState.Camera.Zoom = 5;
            SceneSource sceneSource = CreateRandomSceneSource();
            string mapSourceId = sceneSource.Source.Id;
            MapLayer topLayer = CreateRandomMapLayer(mapSourceId);
            topLayer.Order = 2;
            MapLayer bottomLayer = CreateRandomMapLayer(mapSourceId);
            bottomLayer.Order = 1;
            MapLayer hiddenLayer = CreateRandomMapLayer(mapSourceId);
            hiddenLayer.IsVisible = false;
            MapLayer closerLayer = CreateRandomMapLayer(mapSourceId);
            closerLayer.MinimumZoom = 6;
            MapLayer fartherLayer = CreateRandomMapLayer(mapSourceId);
            fartherLayer.MaximumZoom = 4;
            MapLayer orphanLayer = CreateRandomMapLayer(GetRandomString());
            SetupMapState(mapState);
            SetupSources(sceneSource);
            SetupLayers(topLayer, bottomLayer, hiddenLayer, closerLayer, fartherLayer, orphanLayer);

            // when
            Scene actualScene = await this.sceneService.RetrieveSceneAsync(TestContext.Current.CancellationToken);

            // then
            actualScene.State.Should().BeSameAs(mapState);
            actualScene.Sources.Should().BeEquivalentTo(CreateSceneSources(sceneSource));
            actualScene.Layers.Should().Equal(bottomLayer, topLayer);
            VerifyMapStateRead();
            VerifySourcesRead();
            VerifyLayersRead();
            VerifyNoOtherCalls();
        }
    }
}
