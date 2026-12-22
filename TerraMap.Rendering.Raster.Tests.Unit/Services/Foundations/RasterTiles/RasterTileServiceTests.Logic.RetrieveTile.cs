// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            string inputId = GetRandomString();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            var expectedTile = new Tile();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(inputId, inputTileCoordinate, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedTile);

            // when
            Tile actualTile = await this.rasterTileService.RetrieveTileAsync(
                inputId,
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeSameAs(expectedTile);
            VerifyTileRequest();
            VerifyNoOtherCalls();
        }
    }
}
