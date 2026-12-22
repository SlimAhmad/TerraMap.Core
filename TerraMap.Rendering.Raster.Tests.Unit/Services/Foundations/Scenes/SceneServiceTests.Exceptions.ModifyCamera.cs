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
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyCameraIfCancellationRequestedAsync()
        {
            // given
            MapCamera someMapCamera = CreateRandomMapCamera();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    someMapCamera,
                    cameraTransition: null,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyCameraTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyCameraIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            MapCamera someMapCamera = CreateRandomMapCamera();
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
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    someMapCamera,
                    cameraTransition: null,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyCameraTask.AsTask);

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
