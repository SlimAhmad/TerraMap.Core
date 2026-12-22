// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveLayerByIdIfIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask removeLayerByIdTask =
                this.sceneService.RemoveLayerByIdAsync(invalidId, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    removeLayerByIdTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemoveLayerByIdIfMapIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask removeLayerByIdTask =
                this.sceneService.RemoveLayerByIdAsync(someId, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    removeLayerByIdTask.AsTask);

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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemoveLayerByIdIfLayerIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            SetupMapIsCreated();
            SetupLayers();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: $"Could not find layer with id: {someId}.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask removeLayerByIdTask =
                this.sceneService.RemoveLayerByIdAsync(someId, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    removeLayerByIdTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyMapIsCreatedRead();
            VerifyLayersRead();

            VerifyNoOtherCalls();
        }
    }
}
