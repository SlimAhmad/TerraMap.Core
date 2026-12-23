// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnListenToGesturesIfGestureHandlerIsNullAndLogItAsync()
        {
            // given
            Action noGestureHandler = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Gesture handler is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(noGestureHandler, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    listenToGesturesTask.AsTask);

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
