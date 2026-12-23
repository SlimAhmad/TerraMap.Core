// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfMapCameraIsNullAndLogItAsync(
            )
        {
            // given
            MapCamera noMapCamera = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map camera is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    noMapCamera,
                    cameraTransition: null,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfMapCameraIsInvalidAndLogItAsync(
            )
        {
            // given
            var invalidMapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 91 },
                Zoom = -1,
                Bearing = double.NaN
            };

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(MapCamera.Center),
                value: "Latitude must be between -90 and 90, and longitude between -180 and 180");

            invalidSceneException.UpsertDataList(
                key: nameof(MapCamera.Zoom),
                value: "Value must be 0 or more");

            invalidSceneException.UpsertDataList(
                key: nameof(MapCamera.Bearing),
                value: "Value must be a finite number");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    invalidMapCamera,
                    cameraTransition: null,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfCameraIsTiltedAndLogItAsync()
        {
            // given
            MapCamera tiltedMapCamera = CreateRandomMapCamera();
            tiltedMapCamera.Pitch = 1;

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Pitch is not supported, set it to 0.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    tiltedMapCamera,
                    cameraTransition: null,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfCameraTransitionIsAnimatedAndLogItAsync(
            )
        {
            // given
            MapCamera someMapCamera = CreateRandomMapCamera();
            var flyTransition = new CameraTransition();
            flyTransition.Type = CameraTransitionType.Fly;

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Camera transition Fly is not supported, use Jump.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    someMapCamera,
                    flyTransition,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfMapIsNotFoundAndLogItAsync()
        {
            // given
            MapCamera someMapCamera = CreateRandomMapCamera();

            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask<MapCamera> modifyCameraTask =
                this.sceneService.ModifyCameraAsync(
                    someMapCamera,
                    cameraTransition: null,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyMapStateRead();

            VerifyNoOtherCalls();
        }
    }
}
