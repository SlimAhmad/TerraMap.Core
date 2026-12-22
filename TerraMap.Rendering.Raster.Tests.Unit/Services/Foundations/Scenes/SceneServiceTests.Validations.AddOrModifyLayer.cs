// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfMapLayerIsNullAndLogItAsync(
            )
        {
            // given
            MapLayer noMapLayer = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map layer is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(noMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfMapLayerIsInvalidAndLogItAsync(
            )
        {
            // given
            var invalidMapLayer = new MapLayer();

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(MapLayer.Id),
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: nameof(MapLayer.SourceId),
                value: "Text is required");

            invalidSceneException.UpsertDataList(
                key: nameof(MapLayer.MaximumZoom),
                value: "Value must be more than the minimum zoom, and the minimum zoom must be 0 or more");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(invalidMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfStyleIsNotSupportedAndLogItAsync(
            )
        {
            // given
            MapLayer invalidMapLayer = CreateRandomMapLayer(GetRandomString());

            invalidMapLayer.StyleProperties = new Dictionary<string, object>
            {
                ["text-field"] = GetRandomString()
            };

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Style property text-field is not supported on Line layers.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(invalidMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfStyleIsInvalidAndLogItAsync(
            )
        {
            // given
            MapLayer invalidMapLayer = CreateRandomMapLayer(GetRandomString());

            invalidMapLayer.StyleProperties = new Dictionary<string, object>
            {
                [MapStyleProperties.LineWidth] = -1
            };

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: MapStyleProperties.LineWidth,
                value: "Value is not valid for this style property");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(invalidMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfSourceIsNotFoundAndLogItAsync(
            )
        {
            // given
            MapLayer someMapLayer = CreateRandomMapLayer(GetRandomString());
            SetupSources();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: $"Could not find source with id: {someMapLayer.SourceId}.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(someMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifySourcesRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyLayerIfLayerDoesNotFitSourceAndLogItAsync(
            )
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            MapLayer someMapLayer = CreateRandomMapLayer(sceneSource.Source.Id, MapLayerType.Raster);
            SetupSources(sceneSource);

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Raster layers can't draw a source of type Features.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask addOrModifyLayerTask =
                this.sceneService.AddOrModifyLayerAsync(someMapLayer, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifyLayerTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifySourcesRead();

            VerifyNoOtherCalls();
        }
    }
}
