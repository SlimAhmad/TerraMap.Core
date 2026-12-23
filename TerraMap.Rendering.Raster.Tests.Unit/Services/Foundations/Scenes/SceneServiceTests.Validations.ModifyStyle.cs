// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfSceneStyleIsNullAndLogItAsync()
        {
            // given
            SceneStyle invalidSceneStyle = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map style is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfStyleIsNullAndLogItAsync()
        {
            // given
            var invalidSceneStyle = new SceneStyle();

            var nullSceneException =
                new NullSceneException(
                    message: "Map style is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
        [InlineData(null, null, null)]
        [InlineData(" ", "", " ")]
        [InlineData("address", "document", null)]
        [InlineData("address", null, "source")]
        [InlineData(null, "document", "source")]
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfStyleIsInvalidAndLogItAsync(
            string styleUrl,
            string styleJson,
            string tileSourceId)
        {
            // given
            SceneStyle invalidSceneStyle = CreateRandomSceneStyle();
            invalidSceneStyle.Style.StyleUrl = styleUrl;
            invalidSceneStyle.Style.StyleJson = styleJson;
            invalidSceneStyle.Style.TileSourceId = tileSourceId;

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(MapStyle),
                value: "Exactly one of style address, style document and tile source id is required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfClientHasNoTilesAndLogItAsync()
        {
            // given
            SceneStyle invalidSceneStyle = CreateRandomSceneStyle();
            invalidSceneStyle.TileCapabilities = null;

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Tiles are not supported, the client of the style has no tile provider.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfStyleHasNoTilesAndLogItAsync()
        {
            // given
            SceneStyle invalidSceneStyle = CreateRandomSceneStyle();
            invalidSceneStyle.Style.TileSourceId = null;
            invalidSceneStyle.Style.StyleUrl = GetRandomString();

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Only styles of raster tiles are supported by the raster renderer.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyStyleIfSourceHasOtherTypeAndLogItAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            SceneStyle invalidSceneStyle = CreateRandomSceneStyle();
            invalidSceneStyle.Style.TileSourceId = sceneSource.Source.Id;
            SetupSources(sceneSource);

            var invalidSceneException =
                new InvalidSceneException(
                    message: $"Source {sceneSource.Source.Id} has type Features, " +
                        "remove it before using a style with the same source id.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(invalidSceneStyle, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyStyleTask.AsTask);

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
