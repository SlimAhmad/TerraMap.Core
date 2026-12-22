// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifySourceAsync()
        {
            // given
            Coordinate[] ring = [CreateRandomCoordinate(), CreateRandomCoordinate(), CreateRandomCoordinate()];
            var polygon = new Polygon { OuterRing = [.. ring], Holes = [[.. ring]] };

            SceneSource inputSceneSource = CreateRandomSceneSource(
                CreateRandomCoordinate(),
                new LineString { Coordinates = [.. ring] },
                polygon,
                new MultiPolygon { Polygons = [polygon] });

            SetupSources(inputSceneSource);

            // when
            await this.sceneService.AddOrModifySourceAsync(inputSceneSource, TestContext.Current.CancellationToken);

            // then
            VerifySourcesRead();

            this.sceneBrokerMock.Verify(broker =>
                broker.UpsertSourceAsync(inputSceneSource),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
