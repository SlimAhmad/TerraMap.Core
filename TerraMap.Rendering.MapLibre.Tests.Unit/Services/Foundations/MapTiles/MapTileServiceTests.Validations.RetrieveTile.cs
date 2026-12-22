// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.MapTiles
{
    public partial class MapTileServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveTileIfSourceIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var invalidMapTileException =
                new InvalidMapTileException(
                    message: "Map tile request is invalid, fix the errors and try again.");

            invalidMapTileException.UpsertDataList(
                key: "mapSourceId",
                value: "Text is required");

            var expectedMapTileValidationException =
                new MapTileValidationException(
                    message: "Map tile validation error occurred, fix the errors and try again.",
                    innerException: invalidMapTileException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    invalidId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileValidationException actualMapTileValidationException =
                await Assert.ThrowsAsync<MapTileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileValidationException.Should().BeEquivalentTo(
                expectedMapTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveTileIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate noTileCoordinate = null;

            var nullMapTileException =
                new NullMapTileException(
                    message: "Tile coordinate is null.");

            var expectedMapTileValidationException =
                new MapTileValidationException(
                    message: "Map tile validation error occurred, fix the errors and try again.",
                    innerException: nullMapTileException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    noTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileValidationException actualMapTileValidationException =
                await Assert.ThrowsAsync<MapTileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileValidationException.Should().BeEquivalentTo(
                expectedMapTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
