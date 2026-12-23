// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyOverlayIfOverlayIsNullAndLogItAsync()
        {
            // given
            WebMapOverlay noWebMapOverlay = null;

            var innerSceneException =
                new NullSceneException(message: "Overlay is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.AddOrModifyOverlayAsync(
                noWebMapOverlay,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyOverlayIfAnchorIsNullAndLogItAsync()
        {
            // given
            WebMapOverlay invalidWebMapOverlay = CreateRandomWebMapOverlay();
            invalidWebMapOverlay.Anchor = null;

            var innerSceneException =
                new NullSceneException(message: "Overlay anchor is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.AddOrModifyOverlayAsync(
                invalidWebMapOverlay,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyOverlayIfOverlayIsInvalidAndLogItAsync()
        {
            // given
            var invalidWebMapOverlay = new WebMapOverlay();
            invalidWebMapOverlay.Anchor = new MapAnchor();

            var innerSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            innerSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            innerSceneException.UpsertDataList(
                key: "Element",
                value: "Text is required");

            innerSceneException.UpsertDataList(
                key: "Anchor",
                value: "Valid coordinate, or ids of a source and a feature, are required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.AddOrModifyOverlayAsync(
                invalidWebMapOverlay,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyOverlayIfCoordinateIsInvalidAndLogItAsync()
        {
            // given
            WebMapOverlay invalidWebMapOverlay = CreateRandomWebMapOverlay();

            invalidWebMapOverlay.Anchor.Coordinate = new Coordinate
            {
                Latitude = 91,
                Longitude = 0
            };

            var innerSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            innerSceneException.UpsertDataList(
                key: "Anchor",
                value: "Valid coordinate, or ids of a source and a feature, are required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.AddOrModifyOverlayAsync(
                invalidWebMapOverlay,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifyOverlayIfMapIsNotFoundAndLogItAsync()
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();

            var innerSceneException =
                new NotFoundSceneException(message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask sceneTask = this.sceneService.AddOrModifyOverlayAsync(
                someWebMapOverlay,
                TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(sceneTask.AsTask);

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
