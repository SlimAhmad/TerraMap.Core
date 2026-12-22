// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTopFeatureWithIdOfHitTestableLayersAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapLayer hitTestableLayer = CreateRandomMapLayer(GetRandomString());
            MapLayer otherLayer = CreateRandomMapLayer(GetRandomString());
            otherLayer.IsHitTestable = false;
            MapLayer rasterLayer = CreateRandomMapLayer(GetRandomString(), MapLayerType.Raster);
            Coordinate expectedCoordinate = CreateRandomCoordinate();
            var featureWithoutId = new SceneFeature();
            SceneFeature topFeature = CreateRandomSceneFeature();
            SetupMapIsCreated();
            SetupLayers(hitTestableLayer, otherLayer, rasterLayer);
            SetupFeatures(inputPoint, featureWithoutId, topFeature, CreateRandomSceneFeature());

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectCoordinateAsync(inputPoint, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(expectedCoordinate);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.Should().BeSameAs(topFeature);
            actualSceneFeature.Coordinate.Should().BeSameAs(expectedCoordinate);
            VerifyMapIsCreatedRead();
            VerifyLayersRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.SelectFeaturesAsync(
                    inputPoint,
                    It.Is(SameAs(new List<string> { hitTestableLayer.Id })),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.SelectCoordinateAsync(inputPoint, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoFeatureIfNothingIsHitAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            SetupMapIsCreated();
            SetupLayers();
            SetupFeatures(inputPoint);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.Should().BeNull();
        }

        private static SceneFeature CreateRandomSceneFeature()
        {
            return new SceneFeature
            {
                LayerId = GetRandomString(),
                FeatureId = GetRandomString()
            };
        }

        private void SetupFeatures(ScreenPoint screenPoint, params SceneFeature[] sceneFeatures)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectFeaturesAsync(
                    screenPoint,
                    It.IsAny<List<string>>(),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync([.. sceneFeatures]);
        }
    }
}
