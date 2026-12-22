// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnDrawSceneIfCancellationRequestedAsync()
        {
            // given
            using SKCanvas someCanvas = CreateCanvas();
            Scene someScene = CreateRasterScene();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask drawSceneTask =
                this.surfaceService.DrawSceneAsync(
                    someCanvas,
                    someScene,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(drawSceneTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnDrawSceneIfServiceErrorOccursAndLogItAsync()
        {
            // given
            using SKCanvas someCanvas = CreateCanvas();
            Scene someScene = CreateRasterScene();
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
            ValueTask drawSceneTask =
                this.surfaceService.DrawSceneAsync(
                    someCanvas,
                    someScene,
                    TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    drawSceneTask.AsTask);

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
