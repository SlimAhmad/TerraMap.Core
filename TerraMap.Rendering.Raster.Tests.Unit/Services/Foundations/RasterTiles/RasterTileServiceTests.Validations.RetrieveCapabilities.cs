// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveTileCapabilitiesIfSourceIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidRasterTileException =
                new InvalidRasterTileException(
                    message: "Raster tile request is invalid, fix the errors and try again.");

            invalidRasterTileException.UpsertDataList(
                key: "mapSourceId",
                value: "Text is required");

            var expectedRasterTileValidationException =
                new RasterTileValidationException(
                    message: "Raster tile validation error occurred, fix the errors and try again.",
                    innerException: invalidRasterTileException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    invalidId,
                    TestContext.Current.CancellationToken);

            RasterTileValidationException actualRasterTileValidationException =
                await Assert.ThrowsAsync<RasterTileValidationException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualRasterTileValidationException.Should().BeEquivalentTo(
                expectedRasterTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
