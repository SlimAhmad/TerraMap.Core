// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileStorages
{
    public partial class TileStorageServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullTileStorageException =
                new NullTileStorageException(message: "Tile coordinate is null.");

            var expectedTileStorageValidationException =
                new TileStorageValidationException(
                    message: "Tile storage validation error occurred, fix the errors and try again.",
                    innerException: nullTileStorageException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileStorageService.RetrieveTileByCoordinateAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileStorageValidationException actualTileStorageValidationException =
                await Assert.ThrowsAsync<TileStorageValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileStorageValidationException.Should().BeEquivalentTo(
                expectedTileStorageValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileStorageValidationException))),
                        Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
