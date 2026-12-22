// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnListenToTapsIfTapHandlerIsNullAndLogItAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> noTapHandler = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Tap handler is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(noTapHandler, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    listenToTapsTask.AsTask);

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
