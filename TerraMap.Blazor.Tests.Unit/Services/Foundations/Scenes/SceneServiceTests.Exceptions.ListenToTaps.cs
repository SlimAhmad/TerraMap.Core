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
        public async Task ShouldThrowOperationCanceledExceptionOnListenToTapsIfCancellationRequestedAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(someTapHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToTapsTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnListenToTapsIfMapLibreRejectsChangeAndLogItAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;
            string diagnostic = GetRandomString();
            var jsException = new JSException($"Rejected: {diagnostic}\nError: at map");

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()))
                    .ThrowsAsync(jsException);

            var rejectedSceneException =
                new RejectedSceneException(
                    message: $"MapLibre rejected the change: {diagnostic}",
                    innerException: jsException,
                    data: jsException.Data);

            var expectedSceneDependencyValidationException =
                new SceneDependencyValidationException(
                    message: "Scene dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedSceneException);

            // when
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(someTapHandler, TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    listenToTapsTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(BrowserExceptions))]
        public async Task ShouldThrowDependencyExceptionOnListenToTapsIfBrowserFailsAndLogItAsync(
            Exception browserException)
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()))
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
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(someTapHandler, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTapsTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToTapsIfTimeoutOccursAndLogItAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()))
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
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(someTapHandler, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTapsTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToTapsIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;
            var serviceException = new Exception(GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()))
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
            ValueTask listenToTapsTask =
                this.sceneService.ListenToTapsAsync(someTapHandler, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    listenToTapsTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTapsAsync(It.IsAny<Func<ScreenPoint, ValueTask>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
