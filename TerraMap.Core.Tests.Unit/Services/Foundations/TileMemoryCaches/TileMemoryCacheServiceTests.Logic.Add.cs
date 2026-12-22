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
        public async Task ShouldAddTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Tile randomTile = CreateRandomTile();
            Tile inputTile = randomTile;
            Tile returnedTile = inputTile;
            Tile expectedTile = returnedTile.DeepClone();

            this.tileMemoryCacheBrokerMock.Setup(broker =>
                broker.SetTileAsync(inputTile, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.tileMemoryCacheService.AddTileAsync(inputTile, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.SetTileAsync(inputTile, cancellationToken),
                    Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
