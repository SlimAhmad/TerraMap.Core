// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyLayerIfCancellationRequestedAsync()
        {
            // given
            MapLayer someMapLayer = CreateRandomMapLayer(GetRandomString());
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(someMapLayer, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifyLayerTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyLayerIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            MapLayer someMapLayer = CreateRandomMapLayer(GetRandomString());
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
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(someMapLayer, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    addOrModifyLayerTask.AsTask);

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
