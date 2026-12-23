// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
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
            MapImage mapImage = CreateRandomMapImage();
            var insertedMapLayers = new List<MapLayer>();
            SetupMapIsCreated();
            SetupStyle(CreateRandomSceneStyle());
            SetupSources(sceneSource);
            SetupLayers(topLayer, bottomLayer);
            SetupImages(mapImage);

            this.mapboxBrokerMock.Setup(broker =>
                broker.InsertLayerAsync(It.IsAny<MapLayer>(), null, It.IsAny<CancellationToken>()))
                    .Callback((MapLayer mapLayer, string _, CancellationToken _) => insertedMapLayers.Add(mapLayer));

            // when
            await this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyPartsOfAppRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken),
                    Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateImageAsync(mapImage, TestContext.Current.CancellationToken),
                    Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertSourceAsync(sceneSource, TestContext.Current.CancellationToken),
                    Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(It.IsAny<MapLayer>(), null, TestContext.Current.CancellationToken),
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

            this.mapboxBrokerMock.SetupSequence(broker =>
                broker.InsertSourceAsync(sceneSource, It.IsAny<CancellationToken>()))
                    .Throws(new Exception(GetRandomString()))
                    .Returns(ValueTask.CompletedTask);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken);

            await Assert.ThrowsAnyAsync<Exception>(modifyStyleTask.AsTask);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(inputSceneStyle, TestContext.Current.CancellationToken),
                    Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(currentSceneStyle, CancellationToken.None),
                    Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertSourceAsync(sceneSource, It.IsAny<CancellationToken>()),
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
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectStyleAsync())
                    .ReturnsAsync(sceneStyle);
        }

        private void SetupImages(params MapImage[] mapImages)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectAllImagesAsync())
                    .ReturnsAsync([.. mapImages]);
        }

        private void VerifyPartsOfAppRead()
        {
            this.mapboxBrokerMock.Verify(broker => broker.SelectStyleAsync(), Times.Once);
            this.mapboxBrokerMock.Verify(broker => broker.SelectAllImagesAsync(), Times.Once);
            VerifySourcesRead();
            VerifyLayersRead();
        }
    }
}
