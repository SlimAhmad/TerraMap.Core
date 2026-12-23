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
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToTileFailuresIfCancellationRequestedAsync()
        {
            // given
            Action<MapTileFailure> someTileFailureHandler = _ => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToTileFailuresTask =
                this.sceneService.ListenToTileFailuresAsync(someTileFailureHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToTileFailuresTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnListenToTileFailuresIfMapLibreRejectsItAndLogItAsync()
        {
            // given
            Action<MapTileFailure> someTileFailureHandler = _ => { };
            string diagnostic = GetRandomString();
            var jsException = new JSException($"Rejected: {diagnostic}\nError: at map");

            this.webMapBrokerMock.Setup(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()))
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
            ValueTask listenToTileFailuresTask =
                this.sceneService.ListenToTileFailuresAsync(
                    someTileFailureHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    listenToTileFailuresTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(BrowserExceptions))]
        public async Task ShouldThrowDependencyExceptionOnListenToTileFailuresIfBrowserFailsAndLogItAsync(
            Exception browserException)
        {
            // given
            Action<MapTileFailure> someTileFailureHandler = _ => { };

            this.webMapBrokerMock.Setup(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()))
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
            ValueTask listenToTileFailuresTask =
                this.sceneService.ListenToTileFailuresAsync(
                    someTileFailureHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTileFailuresTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToTileFailuresIfTimeoutOccursAndLogItAsync()
        {
            // given
            Action<MapTileFailure> someTileFailureHandler = _ => { };

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.webMapBrokerMock.Setup(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()))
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
            ValueTask listenToTileFailuresTask =
                this.sceneService.ListenToTileFailuresAsync(
                    someTileFailureHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTileFailuresTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToTileFailuresIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Action<MapTileFailure> someTileFailureHandler = _ => { };
            var serviceException = new Exception(GetRandomString());

            this.webMapBrokerMock.Setup(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()))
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
            ValueTask listenToTileFailuresTask =
                this.sceneService.ListenToTileFailuresAsync(
                    someTileFailureHandler,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    listenToTileFailuresTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToTileFailuresAsync(It.IsAny<Action<MapTileFailure>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
