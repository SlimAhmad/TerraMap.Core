// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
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
            VerifyStyleRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSceneWithStyleBelowLayersAsync()
        {
            // given
            MapState mapState = CreateRandomMapState();
            mapState.Camera.Zoom = 5;
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer mapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            mapLayer.Order = int.MinValue;
            SceneStyle sceneStyle = CreateRandomSceneStyle();
            SetupMapState(mapState);
            SetupSources(sceneSource);
            SetupLayers(mapLayer);

            this.sceneBrokerMock.Setup(broker =>
                broker.SelectStyleAsync())
                    .ReturnsAsync(sceneStyle);

            // when
            Scene actualScene = await this.sceneService.RetrieveSceneAsync(TestContext.Current.CancellationToken);

            // then
            actualScene.Layers.Should().HaveCount(2);
            actualScene.Layers[0].Type.Should().Be(MapLayerType.Raster);
            actualScene.Layers[1].Should().BeSameAs(mapLayer);
            SceneSource styleSource = actualScene.Sources[actualScene.Layers[0].SourceId];
            styleSource.Source.Id.Should().Be(sceneStyle.Style.TileSourceId);
            styleSource.Source.Type.Should().Be(MapSourceType.RasterTiles);
            styleSource.TileCapabilities.Should().BeSameAs(sceneStyle.TileCapabilities);
            VerifyMapStateRead();
            VerifySourcesRead();
            VerifyLayersRead();
            VerifyStyleRead();
            VerifyNoOtherCalls();
        }

        private void VerifyStyleRead() =>
            this.sceneBrokerMock.Verify(broker => broker.SelectStyleAsync(), Times.Once);
    }
}
