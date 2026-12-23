// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowValidationExceptionOnListenToOverlayMovesIfOverlayMoveHandlerIsNullAndLogItAsync()
        {
            // given
            Action<WebMapOverlayMovedEventArgs> noOverlayMoveHandler = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Overlay move handler is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask listenToOverlayMovesTask =
                this.sceneService.ListenToOverlayMovesAsync(
                    noOverlayMoveHandler,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    listenToOverlayMovesTask.AsTask);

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
