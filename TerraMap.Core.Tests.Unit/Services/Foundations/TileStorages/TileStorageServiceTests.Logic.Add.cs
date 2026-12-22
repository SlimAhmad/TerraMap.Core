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
        public async Task ShouldAddTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Tile randomTile = CreateRandomTile();
            Tile inputTile = randomTile;
            Tile returnedTile = inputTile;
            Tile expectedTile = returnedTile.DeepClone();

            this.tileStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceTileAsync(inputTile, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.tileStorageService.AddTileAsync(inputTile, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceTileAsync(inputTile, cancellationToken),
                    Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
