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

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    public partial class TileServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTileCapabilitiesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCapabilities randomTileCapabilities = new Filler<TileCapabilities>().Create();
            TileCapabilities returnedTileCapabilities = randomTileCapabilities;
            TileCapabilities expectedTileCapabilities = returnedTileCapabilities.DeepClone();

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(returnedTileCapabilities);

            // when
            TileCapabilities actualTileCapabilities =
                await this.tileService.RetrieveTileCapabilitiesAsync(cancellationToken);

            // then
            actualTileCapabilities.Should().BeEquivalentTo(expectedTileCapabilities);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
