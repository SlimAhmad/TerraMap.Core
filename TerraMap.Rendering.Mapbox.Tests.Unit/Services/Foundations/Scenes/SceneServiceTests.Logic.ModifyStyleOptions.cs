// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleOptionsAsync()
        {
            // given
            var inputMapStyleOptions = new MapStyleOptions();
            inputMapStyleOptions.Light = MapLightType.Night;
            SetupMapIsCreated();

            // when
            await this.sceneService.ModifyStyleOptionsAsync(
                inputMapStyleOptions,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateStyleOptionsAsync(inputMapStyleOptions, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true, "ground")]
        [InlineData(false, "top")]
        public async Task ShouldKeepLayersOnGroundBelowOtherLayersAsync(bool isOnGround, string expectedNextId)
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer inputMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            inputMapLayer.IsOnGround = isOnGround;
            inputMapLayer.Order = 1;
            MapLayer topMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            topMapLayer.Id = "top";
            topMapLayer.Order = 2;
            MapLayer groundMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            groundMapLayer.Id = "ground";
            groundMapLayer.IsOnGround = true;
            groundMapLayer.Order = 3;
            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(topMapLayer, groundMapLayer);

            // when
            await this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(inputMapLayer, expectedNextId, TestContext.Current.CancellationToken),
                    Times.Once);
        }
    }
}
