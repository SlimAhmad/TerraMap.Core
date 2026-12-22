// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    public partial class TileServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveCapabilitiesIfProviderIsNotRegisteredAndLogItAsync()
        {
            // given
            TileCapabilities noTileCapabilities = null;

            var notSupportedTileException =
                new NotSupportedTileException(
                    message: "Tiles are not supported, no tile provider is registered.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: notSupportedTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTileCapabilities);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.tileService.RetrieveTileCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
