// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyStyleOfTilesWithTileCapabilitiesAsync()
        {
            // given
            var inputMapStyle = new MapStyle();
            inputMapStyle.TileSourceId = GetRandomString();
            var tileCapabilities = new TileCapabilities();

            this.rasterTileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(inputMapStyle.TileSourceId, TestContext.Current.CancellationToken))
                    .ReturnsAsync(tileCapabilities);

            // when
            await this.mapOrchestrationService.ModifyStyleAsync(inputMapStyle, TestContext.Current.CancellationToken);

            // then
            this.rasterTileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(inputMapStyle.TileSourceId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyStyleIsModified(inputMapStyle, tileCapabilities);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyStyleOfAddressWithoutTileCapabilitiesAsync()
        {
            // given
            var inputMapStyle = new MapStyle();
            inputMapStyle.StyleUrl = GetRandomString();

            // when
            await this.mapOrchestrationService.ModifyStyleAsync(inputMapStyle, TestContext.Current.CancellationToken);

            // then
            VerifyStyleIsModified(inputMapStyle, expectedTileCapabilities: null);
            VerifyNoOtherCalls();
        }

        private void VerifyStyleIsModified(MapStyle expectedMapStyle, TileCapabilities expectedTileCapabilities)
        {
            this.sceneServiceMock.Verify(service =>
                service.ModifyStyleAsync(
                    It.Is<SceneStyle>(sceneStyle =>
                        sceneStyle.Style == expectedMapStyle
                            && sceneStyle.TileCapabilities == expectedTileCapabilities),
                    TestContext.Current.CancellationToken),
                        Times.Once);
        }
    }
}
