// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveFrameIfMapIsNotFoundAndLogItAsync()
        {
            // given
            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask<SceneImage> retrieveFrameTask =
                this.sceneService.RetrieveFrameAsync(TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    retrieveFrameTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }
    }
}
