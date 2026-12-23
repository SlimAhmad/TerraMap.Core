// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleByTypeAsync()
        {
            // given
            var mapStyle = new MapStyle();
            mapStyle.TileSourceId = GetRandomString();
            var tileCapabilities = new TileCapabilities();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken))
                    .ReturnsAsync(mapStyle);

            this.rasterTileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(mapStyle.TileSourceId, TestContext.Current.CancellationToken))
                    .ReturnsAsync(tileCapabilities);

            // when
            await this.mapOrchestrationService.ModifyStyleByTypeAsync(
                MapStyleType.Terrain,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken),
                    Times.Once);

            this.rasterTileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(mapStyle.TileSourceId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyStyleIsModified(mapStyle, tileCapabilities);
            VerifyNoOtherCalls();
        }
    }
}
