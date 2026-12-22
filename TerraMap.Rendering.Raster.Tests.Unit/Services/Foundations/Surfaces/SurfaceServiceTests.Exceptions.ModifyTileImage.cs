// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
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
        public async Task ShouldThrowOperationCanceledExceptionOnModifyTileImageIfCancellationRequestedAsync()
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var someTile = new Tile();
            someTile.Content = CreateRandomContent();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    someTileImage,
                    someTile,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyTileImageTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyTileImageIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var someTile = new Tile();
            someTile.Content = CreateRandomContent();
            var serviceException = new Exception(GetRandomString());

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(someTile.Content))
                    .ThrowsAsync(serviceException);

            var failedSurfaceServiceException =
                new FailedSurfaceServiceException(
                    message: "Failed surface service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSurfaceServiceException =
                new SurfaceServiceException(
                    message: "Surface service error occurred, contact support.",
                    innerException: failedSurfaceServiceException);

            // when
            ValueTask modifyTileImageTask =
                this.surfaceService.ModifyTileImageAsync(
                    someTileImage,
                    someTile,
                    TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    modifyTileImageTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            VerifyDecode(someTile.Content);

            VerifyNoOtherCalls();
        }
    }
}
