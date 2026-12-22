// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTiles
{
    public partial class MapboxTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullMapboxTileCoordinateException =
                new NullMapboxTileCoordinateException(message: "Tile coordinate is null.");

            var expectedMapboxTileValidationException =
                new MapboxTileValidationException(
                    message: "Mapbox tile validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileValidationException actualMapboxTileValidationException =
                await Assert.ThrowsAsync<MapboxTileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileValidationException.Should().BeEquivalentTo(
                expectedMapboxTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
