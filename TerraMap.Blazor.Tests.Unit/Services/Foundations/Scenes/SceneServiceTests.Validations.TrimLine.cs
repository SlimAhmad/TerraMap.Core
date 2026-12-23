// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnTrimLineIfInputIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            double invalidFraction = 1.1;
            TimeSpan invalidDuration = TimeSpan.FromSeconds(-1);

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: "MapFeatureId",
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: "Fraction",
                value: "Value must be between 0 and 1");

            invalidSceneException.UpsertDataList(
                key: "Duration",
                value: "Value must be 0 or more");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.TrimLineAsync(
                    invalidId,
                    invalidId,
                    invalidFraction,
                    invalidDuration,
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
        public async Task ShouldThrowValidationExceptionOnTrimLineIfMapIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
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

        [Fact]
        public async Task ShouldThrowValidationExceptionOnTrimLineIfSourceIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);
            SetupMapIsCreated();
            SetupSources();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: $"Could not find source with id: {someId}.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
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
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnTrimLineIfSourceHasTilesAndLogItAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            sceneSource.Source.Type = MapSourceType.RasterTiles;
            string someId = sceneSource.Source.Id;
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);
            SetupMapIsCreated();
            SetupSources(sceneSource);

            var invalidSceneException =
                new InvalidSceneException(
                    message: $"Source {someId} has type RasterTiles, "
                        + "only sources of type Features have features to change.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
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
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }
    }
}
