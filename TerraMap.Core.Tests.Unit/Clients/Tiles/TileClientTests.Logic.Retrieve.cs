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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Tiles
{
    public partial class TileClientTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate inputTileCoordinate = new Filler<TileCoordinate>().Create();
            Tile randomTile = CreateRandomTile();
            Tile retrievedTile = randomTile;
            Tile expectedTile = retrievedTile.DeepClone();

            this.tileOrchestrationServiceMock.Setup(service =>
                service.RetrieveTileAsync(inputTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(retrievedTile);

            // when
            Tile actualTile =
                await this.tileClient.RetrieveTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.tileOrchestrationServiceMock.Verify(service =>
                service.RetrieveTileAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.tileOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
