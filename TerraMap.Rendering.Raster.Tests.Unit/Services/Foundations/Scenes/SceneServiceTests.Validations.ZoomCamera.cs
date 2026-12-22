// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyCameraByZoomIfZoomIsInvalidAndLogItAsync(
            )
        {
            // given
            var invalidPoint = new ScreenPoint(X: double.NaN, Y: double.PositiveInfinity);

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(ScreenPoint.X),
                value: "Value must be a finite number");

            invalidSceneException.UpsertDataList(
                key: nameof(ScreenPoint.Y),
                value: "Value must be a finite number");

            invalidSceneException.UpsertDataList(
                key: "zoomDelta",
                value: "Value must be a finite number");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask<MapCamera> modifyCameraByZoomTask =
                this.sceneService.ModifyCameraByZoomAsync(
                    invalidPoint,
                    zoomDelta: double.NaN,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraByZoomTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnModifyCameraByZoomIfMapIsNotFoundAndLogItAsync(
            )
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
            ValueTask<MapCamera> modifyCameraByZoomTask =
                this.sceneService.ModifyCameraByZoomAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    zoomDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    modifyCameraByZoomTask.AsTask);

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
