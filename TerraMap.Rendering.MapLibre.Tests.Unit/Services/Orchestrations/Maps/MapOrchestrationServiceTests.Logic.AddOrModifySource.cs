// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Theory]
        [InlineData(MapSourceType.RasterTiles)]
        [InlineData(MapSourceType.VectorTiles)]
        public async Task ShouldAddOrModifyTileSourceWithTileCapabilitiesAsync(MapSourceType mapSourceType)
        {
            // given
            var inputMapSource = new MapSource
            {
                Id = GetRandomString(),
                Type = mapSourceType
            };

            var tileCapabilities = new TileCapabilities();

            this.mapTileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(inputMapSource.Id, TestContext.Current.CancellationToken))
                    .ReturnsAsync(tileCapabilities);

            // when
            await this.mapOrchestrationService.AddOrModifySourceAsync(
                inputMapSource,
                TestContext.Current.CancellationToken);

            // then
            this.mapTileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(inputMapSource.Id, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifySourceIsAdded(inputMapSource, tileCapabilities);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddOrModifyFeatureSourceWithoutTileCapabilitiesAsync()
        {
            // given
            var inputMapSource = new MapSource();
            inputMapSource.Type = MapSourceType.Features;

            // when
            await this.mapOrchestrationService.AddOrModifySourceAsync(
                inputMapSource,
                TestContext.Current.CancellationToken);

            // then
            VerifySourceIsAdded(inputMapSource, expectedTileCapabilities: null);
            VerifyNoOtherCalls();
        }

        private void VerifySourceIsAdded(MapSource expectedMapSource, TileCapabilities expectedTileCapabilities)
        {
            this.sceneServiceMock.Verify(service =>
                service.AddOrModifySourceAsync(
                    It.Is<SceneSource>(sceneSource =>
                        sceneSource.Source == expectedMapSource
                            && sceneSource.TileCapabilities == expectedTileCapabilities),
                    TestContext.Current.CancellationToken),
                        Times.Once);
        }
    }
}
