// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveSceneImageIfCancellationRequestedAsync()
        {
            // given
            MapImage someMapImage = CreateRandomMapImage();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<SceneImage> retrieveSceneImageTask =
                this.surfaceService.RetrieveSceneImageAsync(
                    someMapImage,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveSceneImageTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveSceneImageIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MapImage someMapImage = CreateRandomMapImage();
            var serviceException = new Exception(GetRandomString());

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(someMapImage.Content))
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
            ValueTask<SceneImage> retrieveSceneImageTask =
                this.surfaceService.RetrieveSceneImageAsync(
                    someMapImage,
                    TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    retrieveSceneImageTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            VerifyDecode(someMapImage.Content);

            VerifyNoOtherCalls();
        }
    }
}
