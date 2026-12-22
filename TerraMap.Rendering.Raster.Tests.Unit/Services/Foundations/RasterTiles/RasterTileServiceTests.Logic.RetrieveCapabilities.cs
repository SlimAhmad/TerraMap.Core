// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileCapabilitiesAsync()
        {
            // given
            string inputId = GetRandomString();
            var mapCapabilities = new MapCapabilities();
            mapCapabilities.Tiles = new TileCapabilities();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(inputId, TestContext.Current.CancellationToken))
                    .ReturnsAsync(mapCapabilities);

            // when
            TileCapabilities actualTileCapabilities = await this.rasterTileService.RetrieveTileCapabilitiesAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            actualTileCapabilities.Should().BeSameAs(mapCapabilities.Tiles);
            VerifyCapabilitiesRequest();
            VerifyNoOtherCalls();
        }
    }
}
