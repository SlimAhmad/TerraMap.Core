// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyStyleIfCancellationRequestedAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyStyleTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyStyleIfServiceErrorOccursAndLogItAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();
            var serviceException = new Exception(GetRandomString());

            this.sceneBrokerMock.Setup(broker =>
                broker.UpdateStyleAsync(someSceneStyle))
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
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyStyleTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.sceneBrokerMock.Verify(broker =>
                broker.UpdateStyleAsync(someSceneStyle),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
