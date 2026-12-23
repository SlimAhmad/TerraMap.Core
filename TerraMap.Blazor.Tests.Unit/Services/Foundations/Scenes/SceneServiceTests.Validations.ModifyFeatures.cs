// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyFeaturesIfTransitionIsNullAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition nullFeatureTransition = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Feature transition is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    nullFeatureTransition,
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
        public async Task ShouldThrowValidationExceptionOnModifyFeaturesIfInputIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            List<MapFeature> invalidMapFeatures = [CreateRandomMapFeature(new Coordinate { Latitude = 91 })];
            var invalidFeatureTransition = new FeatureTransition();
            invalidFeatureTransition.Duration = TimeSpan.FromSeconds(-1);

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: "Features",
                value: "Every feature must have an id and a valid geometry");

            invalidSceneException.UpsertDataList(
                key: nameof(FeatureTransition.Duration),
                value: "Value must be 0 or more");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.ModifyFeaturesAsync(
                    invalidId,
                    invalidMapFeatures,
                    invalidFeatureTransition,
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
        public async Task ShouldThrowValidationExceptionOnModifyFeaturesIfMapIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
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
        public async Task ShouldThrowValidationExceptionOnModifyFeaturesIfSourceIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();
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
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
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
        public async Task ShouldThrowValidationExceptionOnModifyFeaturesIfSourceHasTilesAndLogItAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            sceneSource.Source.Type = MapSourceType.RasterTiles;
            string someId = sceneSource.Source.Id;
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();
            SetupMapIsCreated();
            SetupSources(sceneSource);

            var invalidSceneException =
                new InvalidSceneException(
                    message: $"Source {someId} has type RasterTiles, only sources of type Features have features to change.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask featuresTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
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
