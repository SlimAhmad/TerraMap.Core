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
        public async Task ShouldThrowValidationExceptionOnRetrieveTileCapabilitiesIfSourceIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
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
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    invalidId,
                    TestContext.Current.CancellationToken);

            MapTileValidationException actualMapTileValidationException =
                await Assert.ThrowsAsync<MapTileValidationException>(
                    retrieveTileCapabilitiesTask.AsTask);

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
