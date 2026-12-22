// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyFrameIfCancellationRequestedAsync()
        {
            // given
            var someSceneImage = new SceneImage();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyFrameTask =
                this.surfaceService.ModifyFrameAsync(someSceneImage, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyFrameTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyFrameIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var someSceneImage = new SceneImage();
            var serviceException = new Exception(GetRandomString());

            this.surfaceBrokerMock.Setup(broker =>
                broker.UpdateFrameAsync(someSceneImage))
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
            ValueTask modifyFrameTask =
                this.surfaceService.ModifyFrameAsync(someSceneImage, TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    modifyFrameTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.UpdateFrameAsync(someSceneImage),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
