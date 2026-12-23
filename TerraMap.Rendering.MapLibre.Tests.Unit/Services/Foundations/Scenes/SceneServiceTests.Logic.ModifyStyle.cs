// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleAndKeepPartsOfAppAsync()
        {
            // given
            SceneStyle inputSceneStyle = CreateRandomSceneStyle();
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer topLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            topLayer.Order = 2;
            MapLayer bottomLayer = CreateRandomMapLayer(sceneSource.Source.Id);
            bottomLayer.Order = 1;
            SceneImage sceneImage = CreateRandomSceneImage();
            var insertedMapLayers = new List<MapLayer>();
            SetupMapIsCreated();
            SetupStyle(CreateRandomSceneStyle());
            SetupSources(sceneSource);
            SetupLayers(topLayer, bottomLayer);
            SetupImages(sceneImage);

            this.mapLibreBrokerMock.Setup(broker =>
                broker.InsertLayerAsync(It.IsAny<MapLayer>(), null))
                    .Callback((MapLayer mapLayer, string _) => insertedMapLayers.Add(mapLayer));

            // when
            await this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyPartsOfAppRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateImageAsync(sceneImage),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertSourceAsync(sceneSource),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(It.IsAny<MapLayer>(), null),
                    Times.Exactly(2));

            insertedMapLayers.Should().Equal(bottomLayer, topLayer);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRestoreStyleOnModifyStyleIfPartOfAppDoesNotFitAsync()
        {
            // given
            SceneStyle inputSceneStyle = CreateRandomSceneStyle();
            SceneStyle currentSceneStyle = CreateRandomSceneStyle();
            SceneSource sceneSource = CreateRandomSceneSource();
            SetupMapIsCreated();
            SetupStyle(currentSceneStyle);
            SetupSources(sceneSource);
            SetupLayers();
            SetupImages();

            this.mapLibreBrokerMock.SetupSequence(broker =>
                broker.InsertSourceAsync(sceneSource))
                    .Throws(new Exception(GetRandomString()))
                    .Returns(ValueTask.CompletedTask);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            await Assert.ThrowsAnyAsync<Exception>(modifyStyleTask.AsTask);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(currentSceneStyle),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertSourceAsync(sceneSource),
                    Times.Exactly(2));
        }

        private static SceneStyle CreateRandomSceneStyle()
        {
            return new SceneStyle
            {
                Style = new MapStyle
                {
                    Id = GetRandomString(),
                    Name = GetRandomString(),
                    StyleUrl = GetRandomString()
                },

                TileCapabilities = new TileCapabilities()
            };
        }

        private void SetupStyle(SceneStyle sceneStyle)
        {
            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectStyleAsync())
                    .ReturnsAsync(sceneStyle);
        }

        private void SetupImages(params SceneImage[] sceneImages)
        {
            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectAllImagesAsync())
                    .ReturnsAsync([.. sceneImages]);
        }

        private void VerifyPartsOfAppRead()
        {
            this.mapLibreBrokerMock.Verify(broker => broker.SelectStyleAsync(), Times.Once);
            this.mapLibreBrokerMock.Verify(broker => broker.SelectAllImagesAsync(), Times.Once);
            VerifySourcesRead();
            VerifyLayersRead();
        }
    }
}
