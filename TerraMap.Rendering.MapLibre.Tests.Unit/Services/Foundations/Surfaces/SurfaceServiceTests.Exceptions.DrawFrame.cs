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
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnDrawFrameIfCancellationRequestedAsync()
        {
            // given
            using SKCanvas someCanvas = CreateCanvas();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask drawFrameTask =
                this.surfaceService.DrawFrameAsync(someCanvas, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(drawFrameTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnDrawFrameIfServiceErrorOccursAndLogItAsync()
        {
            // given
            using SKCanvas someCanvas = CreateCanvas();
            var serviceException = new Exception(GetRandomString());

            this.surfaceBrokerMock.Setup(broker =>
                broker.DrawFrameAsync(someCanvas))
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
            ValueTask drawFrameTask =
                this.surfaceService.DrawFrameAsync(someCanvas, TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    drawFrameTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawFrameAsync(someCanvas),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
