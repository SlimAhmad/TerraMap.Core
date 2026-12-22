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
    }
}
