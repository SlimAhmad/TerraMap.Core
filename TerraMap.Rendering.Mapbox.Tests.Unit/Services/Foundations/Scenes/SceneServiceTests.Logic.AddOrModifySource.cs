// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddSourceIfItIsNewAsync()
        {
            // given
            Coordinate[] ring = [CreateRandomCoordinate(), CreateRandomCoordinate(), CreateRandomCoordinate()];
            var polygon = new Polygon { OuterRing = [.. ring], Holes = [[.. ring]] };

            SceneSource inputSceneSource = CreateRandomSceneSource(
                CreateRandomCoordinate(),
                new LineString { Coordinates = [.. ring] },
                polygon,
                new MultiPolygon { Polygons = [polygon] });

            SetupMapIsCreated();
            SetupSources(CreateRandomSceneSource());

            // when
            await this.sceneService.AddOrModifySourceAsync(inputSceneSource, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertSourceAsync(inputSceneSource, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyFeaturesIfFeatureSourceExistsAsync()
        {
            // given
            SceneSource inputSceneSource = CreateRandomSceneSource();
            SetupMapIsCreated();
            SetupSources(inputSceneSource);

            // when
            await this.sceneService.AddOrModifySourceAsync(inputSceneSource, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateSourceFeaturesAsync(inputSceneSource, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(MapSourceType.RasterTiles)]
        [InlineData(MapSourceType.VectorTiles)]
        public async Task ShouldModifySourceIfTileSourceExistsAsync(MapSourceType mapSourceType)
        {
            // given
            SceneSource inputSceneSource = CreateRandomSceneSource();
            inputSceneSource.Source.Type = mapSourceType;
            inputSceneSource.TileCapabilities = new TileCapabilities();
            SetupMapIsCreated();
            SetupSources(inputSceneSource);

            // when
            await this.sceneService.AddOrModifySourceAsync(inputSceneSource, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateSourceAsync(inputSceneSource),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
