// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyTileImageAsFailedIfCancellationRequestedAsync()
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyTileImageAsFailedTask =
                this.surfaceService.ModifyTileImageAsFailedAsync(
                    someTileImage,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyTileImageAsFailedTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyTileImageAsFailedIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            TileImage someTileImage = CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));
            var serviceException = new Exception(GetRandomString());

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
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
            ValueTask modifyTileImageAsFailedTask =
                this.surfaceService.ModifyTileImageAsFailedAsync(
                    someTileImage,
                    TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    modifyTileImageAsFailedTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            VerifyDateRead();

            VerifyNoOtherCalls();
        }
    }
}
