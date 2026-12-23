// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.JSInterop;
using Moq;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyOverlayIfCancellationRequestedAsync()
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifyOverlayTask =
                this.sceneService.AddOrModifyOverlayAsync(
                    someWebMapOverlay,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifyOverlayTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnAddOrModifyOverlayIfMapLibreRejectsChangeAndLogItAsync()
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();
            string diagnostic = GetRandomString();
            var jsException = new JSException($"Rejected: {diagnostic}\nError: at map");

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ThrowsAsync(jsException);

            var rejectedSceneException =
                new RejectedSceneException(
                    message: $"The map rejected the change: {diagnostic}",
                    innerException: jsException,
                    data: jsException.Data);

            var expectedSceneDependencyValidationException =
                new SceneDependencyValidationException(
                    message: "Scene dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedSceneException);

            // when
            ValueTask addOrModifyOverlayTask =
                this.sceneService.AddOrModifyOverlayAsync(
                    someWebMapOverlay,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    addOrModifyOverlayTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(BrowserExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyOverlayIfBrowserFailsAndLogItAsync(
            Exception browserException)
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ThrowsAsync(browserException);

            var failedSceneDependencyException =
                new FailedSceneDependencyException(
                    message: "Failed scene dependency error occurred, contact support.",
                    innerException: browserException,
                    data: browserException.Data);

            var expectedSceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: failedSceneDependencyException);

            // when
            ValueTask addOrModifyOverlayTask =
                this.sceneService.AddOrModifyOverlayAsync(
                    someWebMapOverlay,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    addOrModifyOverlayTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyOverlayIfTimeoutOccursAndLogItAsync()
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutSceneException =
                new TimeoutSceneException(
                    message: "Failed scene timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: timeoutSceneException);

            // when
            ValueTask addOrModifyOverlayTask =
                this.sceneService.AddOrModifyOverlayAsync(
                    someWebMapOverlay,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    addOrModifyOverlayTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyOverlayIfServiceErrorOccursAndLogItAsync()
        {
            // given
            WebMapOverlay someWebMapOverlay = CreateRandomWebMapOverlay();
            var serviceException = new Exception(GetRandomString());

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ThrowsAsync(serviceException);

            var failedSceneServiceException =
                new FailedSceneServiceException(
                    message: "Failed scene service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSceneServiceException =
                new SceneServiceException(
                    message: "Scene service error occurred, contact support.",
                    innerException: failedSceneServiceException);

            // when
            ValueTask addOrModifyOverlayTask =
                this.sceneService.AddOrModifyOverlayAsync(
                    someWebMapOverlay,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    addOrModifyOverlayTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }
    }
}
