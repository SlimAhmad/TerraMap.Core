// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddLayerBelowNextLayerAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string mapSourceId = sceneSource.Source.Id;
            MapLayer inputMapLayer = CreateRandomMapLayer(mapSourceId);
            inputMapLayer.Order = 2;
            MapLayer lowerMapLayer = CreateRandomMapLayer(mapSourceId);
            lowerMapLayer.Order = 1;
            MapLayer nextMapLayer = CreateRandomMapLayer(mapSourceId);
            nextMapLayer.Order = 3;
            MapLayer topMapLayer = CreateRandomMapLayer(mapSourceId);
            topMapLayer.Order = 4;

            inputMapLayer.StyleProperties = new Dictionary<string, object>
            {
                [MapStyleProperties.LineColor] = "#FF0000",
                [MapStyleProperties.LineWidth] = 3
            };

            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(topMapLayer, lowerMapLayer, nextMapLayer);

            // when
            await this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();
            VerifyLayersRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(inputMapLayer, nextMapLayer.Id, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("a", "b", "b")]
        [InlineData("b", "a", null)]
        public async Task ShouldOrderLayersByIdIfOrderIsSameAsync(string inputId, string otherId, string expectedNextId)
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer inputMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            inputMapLayer.Id = inputId;
            MapLayer otherMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            otherMapLayer.Id = otherId;
            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(otherMapLayer);

            // when
            await this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(inputMapLayer, expectedNextId, TestContext.Current.CancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldReplaceLayerIfItExistsAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer currentMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            MapLayer inputMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            inputMapLayer.Id = currentMapLayer.Id;
            string noNextMapLayerId = null;
            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(currentMapLayer);

            // when
            await this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();
            VerifyLayersRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteLayerByIdAsync(currentMapLayer.Id, TestContext.Current.CancellationToken),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(inputMapLayer, noNextMapLayerId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldKeepCurrentLayerIfNewLayerIsRejectedAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer currentMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            MapLayer inputMapLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            inputMapLayer.Id = currentMapLayer.Id;
            SetupMapIsCreated();
            SetupSources(sceneSource);
            SetupLayers(currentMapLayer);

            this.mapLibreBrokerMock.Setup(broker =>
                broker.InsertLayerAsync(inputMapLayer, null, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new Exception(GetRandomString()));

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(inputMapLayer, TestContext.Current.CancellationToken);

            await Assert.ThrowsAnyAsync<Exception>(addOrModifyLayerTask.AsTask);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(currentMapLayer, null, CancellationToken.None),
                    Times.Once);
        }
    }
}
