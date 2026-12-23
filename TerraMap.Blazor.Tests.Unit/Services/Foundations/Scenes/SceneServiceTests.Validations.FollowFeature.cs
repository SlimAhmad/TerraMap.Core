// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnFollowFeatureIfFeatureCameraIsNullAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            FeatureCamera noFeatureCamera = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Feature camera is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.FollowFeatureAsync(
                    someId,
                    someMapFeatureId,
                    noFeatureCamera,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    featuresTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnFollowFeatureIfInputIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidFeatureCamera = new FeatureCamera { Zoom = -1, Pitch = 90 };

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: "MapSourceId",
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: "MapFeatureId",
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: nameof(FeatureCamera.Zoom),
                value: "Value must be 0 or more");

            invalidSceneException.UpsertDataList(
                key: nameof(FeatureCamera.Pitch),
                value: "Value must be between 0 and 85");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.FollowFeatureAsync(
                    invalidId,
                    invalidId,
                    invalidFeatureCamera,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    featuresTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnFollowFeatureIfMapIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            FeatureCamera someFeatureCamera = CreateRandomFeatureCamera();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.FollowFeatureAsync(
                    someId,
                    someMapFeatureId,
                    someFeatureCamera,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    featuresTask.AsTask);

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
