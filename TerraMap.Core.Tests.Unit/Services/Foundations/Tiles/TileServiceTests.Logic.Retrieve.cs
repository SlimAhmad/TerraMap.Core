// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Force.DeepCloner;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    public partial class TileServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate randomTileCoordinate = CreateRandomTileCoordinate();
            TileCoordinate inputTileCoordinate = randomTileCoordinate;
            Tile randomTile = CreateRandomTile(inputTileCoordinate);
            Tile retrievedTile = randomTile;
            Tile expectedTile = retrievedTile.DeepClone();

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(inputTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(retrievedTile);

            // when
            Tile actualTile =
                await this.tileService.RetrieveTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
