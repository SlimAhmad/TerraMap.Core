// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyTileImageIfTileImageIsNullAndLogItAsync(
            )
        {
            // given
            TileImage noTileImage = null;
            var someTile = new Tile();

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Tile image is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    noTileImage,
                    someTile,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyTileImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyTileImageIfTileIsNullAndLogItAsync()
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            Tile noTile = null;

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Tile is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    someTileImage,
                    noTile,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyTileImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyTileImageIfTileIsInvalidAndLogItAsync(
            )
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var invalidTile = new Tile();

            var invalidSurfaceException =
                new InvalidSurfaceException(
                    message: "Surface is invalid, fix the errors and try again.");

            invalidSurfaceException.UpsertDataList(
                key: nameof(Tile.Content),
                value: "Content is required");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: invalidSurfaceException);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    someTileImage,
                    invalidTile,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyTileImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyTileImageIfTileIsNotDecodedAndLogItAsync(
            )
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var someTile = new Tile();
            someTile.Content = CreateRandomContent();

            var invalidSurfaceException =
                new InvalidSurfaceException(
                    message: "Tile is not an image that can be decoded, such as PNG, JPEG or WebP.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: invalidSurfaceException);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    someTileImage,
                    someTile,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyTileImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyDecode(someTile.Content);

            VerifyNoOtherCalls();
        }
    }
}
