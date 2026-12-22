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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullTileCoordinateException =
                new NullTileCoordinateException(message: "Tile coordinate is null.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: nullTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
