// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.MapTiles
{
    public partial class MapTileServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            string inputId = GetRandomString();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            var expectedTile = new Tile();

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(inputId, inputTileCoordinate, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedTile);

            // when
            Tile actualTile = await this.mapTileService.RetrieveTileAsync(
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
