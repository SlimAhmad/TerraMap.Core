// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifySourceIfCancellationRequestedAsync()
        {
            // given
            SceneSource someSceneSource = CreateRandomSceneSource();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(someSceneSource, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifySourceTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifySourceIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            SceneSource someSceneSource = CreateRandomSceneSource();
            var serviceException = new Exception(GetRandomString());

            this.sceneBrokerMock.Setup(broker =>
                broker.SelectAllSourcesAsync())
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
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(someSceneSource, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    addOrModifySourceTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            VerifySourcesRead();

            VerifyNoOtherCalls();
        }
    }
}
