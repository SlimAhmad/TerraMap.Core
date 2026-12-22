// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;

namespace TerraMap.Providers.OpenStreetMap.Tests.Unit.Services.Foundations.OpenStreetMapTiles
{
    public partial class OpenStreetMapTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullOpenStreetMapTileCoordinateException =
                new NullOpenStreetMapTileCoordinateException(message: "Tile coordinate is null.");

            var expectedOpenStreetMapTileValidationException =
                new OpenStreetMapTileValidationException(
                    message: "OpenStreetMap tile validation error occurred, fix the errors and try again.",
                    innerException: nullOpenStreetMapTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileValidationException actualOpenStreetMapTileValidationException =
                await Assert.ThrowsAsync<OpenStreetMapTileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileValidationException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-1, 0, 0, "Zoom", "Value must be between 0 and 30")]
        [InlineData(31, 0, 0, "Zoom", "Value must be between 0 and 30")]
        [InlineData(3, 8, 7, "X", "Value must be between 0 and 7")]
        [InlineData(3, 7, -1, "Y", "Value must be between 0 and 7")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsInvalidAndLogItAsync(
            int zoom,
            long x,
            long y,
            string parameter,
            string expectedMessage)
        {
            // given
            var invalidTileCoordinate = new TileCoordinate { Zoom = zoom, X = x, Y = y };

            var invalidOpenStreetMapTileCoordinateException =
                new InvalidOpenStreetMapTileCoordinateException(
                    message: "Tile coordinate is invalid, fix the errors and try again.");

            invalidOpenStreetMapTileCoordinateException.UpsertDataList(
                key: parameter,
                value: expectedMessage);

            var expectedOpenStreetMapTileValidationException =
                new OpenStreetMapTileValidationException(
                    message: "OpenStreetMap tile validation error occurred, fix the errors and try again.",
                    innerException: invalidOpenStreetMapTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    invalidTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileValidationException actualOpenStreetMapTileValidationException =
                await Assert.ThrowsAsync<OpenStreetMapTileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileValidationException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
