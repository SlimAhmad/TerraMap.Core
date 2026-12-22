// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddStateIfMapStateIsNullAndLogItAsync()
        {
            // given
            MapState noMapState = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map state is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(noMapState, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddStateIfMapViewportIsNullAndLogItAsync()
        {
            // given
            MapState invalidMapState = CreateRandomMapState();
            invalidMapState.Viewport = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map viewport is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(invalidMapState, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddStateIfMapCameraIsNullAndLogItAsync()
        {
            // given
            MapState invalidMapState = CreateRandomMapState();
            invalidMapState.Camera = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map camera is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(invalidMapState, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddStateIfConstraintsAreInvalidAndLogItAsync()
        {
            // given
            MapState invalidMapState = CreateRandomMapState();

            invalidMapState.Constraints = new CameraConstraints
            {
                MinimumZoom = 5,
                MaximumZoom = 4,
                MaximumPitch = 86,
                Bounds = new CoordinateBounds { South = 1, North = 1, East = 1 }
            };

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(CameraConstraints.MaximumZoom),
                value: "Value must be more than the minimum zoom, and the minimum zoom must be 0 or more");

            invalidSceneException.UpsertDataList(
                key: nameof(CameraConstraints.MaximumPitch),
                value: "Value must be between 0 and 85");

            invalidSceneException.UpsertDataList(
                key: nameof(CameraConstraints.Bounds),
                value: "South must be below north, and west must be below east");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(invalidMapState, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addStateTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
