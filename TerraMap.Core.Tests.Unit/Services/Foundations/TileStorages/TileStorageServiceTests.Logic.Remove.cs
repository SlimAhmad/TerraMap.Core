// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileStorages
{
    public partial class TileStorageServiceTests
    {
        [Fact]
        public async Task ShouldRemoveTileByCoordinateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            var storedTile = new Tile();
            storedTile.Coordinate = inputTileCoordinate;

            this.tileStorageBrokerMock.Setup(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, cancellationToken))
                    .ReturnsAsync(storedTile);

            this.tileStorageBrokerMock.Setup(broker =>
                broker.DeleteTileAsync(storedTile, cancellationToken))
                    .ReturnsAsync(storedTile);

            // when
            Tile actualTile =
                await this.tileStorageService.RemoveTileByCoordinateAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeSameAs(storedTile);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.DeleteTileAsync(storedTile, cancellationToken),
                    Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotRemoveTileByCoordinateIfTileIsNotStoredAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile noTile = null;

            this.tileStorageBrokerMock.Setup(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, cancellationToken))
                    .ReturnsAsync(noTile);

            // when
            Tile actualTile =
                await this.tileStorageService.RemoveTileByCoordinateAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeNull();

            this.tileStorageBrokerMock.Verify(broker =>
                broker.SelectTileByCoordinateAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
