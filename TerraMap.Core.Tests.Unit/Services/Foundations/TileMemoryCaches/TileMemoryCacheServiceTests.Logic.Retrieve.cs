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

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileMemoryCaches
{
    public partial class TileMemoryCacheServiceTests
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

            this.tileMemoryCacheBrokerMock.Setup(broker =>
                broker.GetTileAsync(inputTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.GetTileAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoTileIfTileIsMissingAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            Tile noTile = null;

            this.tileMemoryCacheBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTile);

            // when
            Tile actualTile =
                await this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeNull();

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
