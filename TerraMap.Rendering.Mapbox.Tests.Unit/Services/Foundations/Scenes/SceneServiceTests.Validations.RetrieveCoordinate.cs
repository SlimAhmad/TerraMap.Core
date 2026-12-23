// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveCoordinateByPointIfPointIsInvalidAndLogItAsync()
        {
            // given
            var invalidScreenPoint = new ScreenPoint(X: double.NaN, Y: double.PositiveInfinity);

            var innerSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            innerSceneException.UpsertDataList(
                key: "X",
                value: "Value must be a finite number");

            innerSceneException.UpsertDataList(
                key: "Y",
                value: "Value must be a finite number");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask<Coordinate> sceneTask = this.sceneService.RetrieveCoordinateByPointAsync(
                invalidScreenPoint,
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
        public async Task ShouldThrowValidationExceptionOnRetrieveCoordinateByPointIfMapIsNotFoundAndLogItAsync()
        {
            // given
            ScreenPoint someScreenPoint = CreateRandomScreenPoint();

            var innerSceneException =
                new NotFoundSceneException(message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: innerSceneException);

            // when
            ValueTask<Coordinate> sceneTask = this.sceneService.RetrieveCoordinateByPointAsync(
                someScreenPoint,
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
