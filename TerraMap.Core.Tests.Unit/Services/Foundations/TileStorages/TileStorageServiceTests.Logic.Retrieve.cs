// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileStorages
{
    public partial class TileStorageServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Tile randomTile = CreateRandomTile();
            TileCoordinate inputTileCoordinate = randomTile.Coordinate;
            Tile returnedTile = randomTile;
            Tile expectedTile = returnedTile.DeepClone();

            this.tileStorageBrokerMock.Setup(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.tileStorageService.RetrieveTileByCoordinateAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoTileIfTileIsMissingAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            Tile noTile = null;

            this.tileStorageBrokerMock.Setup(broker =>
                broker.SelectTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTile);

            // when
            Tile actualTile =
                await this.tileStorageService.RetrieveTileByCoordinateAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeNull();

            this.tileStorageBrokerMock.Verify(broker =>
                broker.SelectTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
