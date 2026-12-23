// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyCameraByRotationIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyCameraByRotationTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyCameraByRotationIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.sceneBrokerMock.Setup(broker =>
                broker.SelectStateAsync())
                    .ThrowsAsync(serviceException);

            var failedSceneServiceException =
                new FailedSceneServiceException(
                    message: "Failed scene service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSceneServiceException =
                new SceneServiceException(
                    message: "Scene service error occurred, contact support.",
                    innerException: failedSceneServiceException);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyCameraByRotationTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            VerifyMapStateRead();

            VerifyNoOtherCalls();
        }
    }
}
