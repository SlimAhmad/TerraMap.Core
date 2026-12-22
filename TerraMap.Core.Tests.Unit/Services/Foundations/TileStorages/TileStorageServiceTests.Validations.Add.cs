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
        public async Task ShouldThrowValidationExceptionOnAddIfTileIsNullAndLogItAsync()
        {
            // given
            Tile nullTile = null;

            var nullTileStorageException =
                new NullTileStorageException(message: "Tile is null.");

            var expectedTileStorageValidationException =
                new TileStorageValidationException(
                    message: "Tile storage validation error occurred, fix the errors and try again.",
                    innerException: nullTileStorageException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(
                    nullTile,
                    TestContext.Current.CancellationToken);

            TileStorageValidationException actualTileStorageValidationException =
                await Assert.ThrowsAsync<TileStorageValidationException>(
                    addTileTask.AsTask);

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

        [Theory]
        [InlineData(null)]
        [InlineData(new byte[0])]
        public async Task ShouldThrowValidationExceptionOnAddIfTileIsInvalidAndLogItAsync(byte[] invalidContent)
        {
            // given
            var invalidTile = new Tile { Content = invalidContent };

            var invalidTileStorageException =
                new InvalidTileStorageException(
                    message: "Tile is invalid, fix the errors and try again.");

            invalidTileStorageException.UpsertDataList(
                key: nameof(Tile.Coordinate),
                value: "Value is required");

            invalidTileStorageException.UpsertDataList(
                key: nameof(Tile.Content),
                value: "Value is required");

            var expectedTileStorageValidationException =
                new TileStorageValidationException(
                    message: "Tile storage validation error occurred, fix the errors and try again.",
                    innerException: invalidTileStorageException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(
                    invalidTile,
                    TestContext.Current.CancellationToken);

            TileStorageValidationException actualTileStorageValidationException =
                await Assert.ThrowsAsync<TileStorageValidationException>(
                    addTileTask.AsTask);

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
