// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToGesturesIfCancellationRequestedAsync()
        {
            // given
            Action someGestureHandler = () => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(someGestureHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToGesturesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnListenToGesturesIfMapboxRejectsChangeAndLogItAsync()
        {
            // given
            Action someGestureHandler = () => { };
            string diagnostic = GetRandomString();
            var mapboxRejectionException = new MapboxRejectionException(diagnostic);

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()))
                    .ThrowsAsync(mapboxRejectionException);

            var rejectedSceneException =
                new RejectedSceneException(
                    message: $"The map rejected the change: {diagnostic}",
                    innerException: mapboxRejectionException,
                    data: mapboxRejectionException.Data);

            var expectedSceneDependencyValidationException =
                new SceneDependencyValidationException(
                    message: "Scene dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedSceneException);

            // when
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(someGestureHandler, TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    listenToGesturesTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToGesturesIfMapboxFailsAndLogItAsync()
        {
            // given
            var mapboxException = new MapboxException(GetRandomString());
            Action someGestureHandler = () => { };

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()))
                    .ThrowsAsync(mapboxException);

            var failedSceneDependencyException =
                new FailedSceneDependencyException(
                    message: "Failed scene dependency error occurred, contact support.",
                    innerException: mapboxException,
                    data: mapboxException.Data);

            var expectedSceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: failedSceneDependencyException);

            // when
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(someGestureHandler, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToGesturesTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToGesturesIfTimeoutOccursAndLogItAsync()
        {
            // given
            Action someGestureHandler = () => { };

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()))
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
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(someGestureHandler, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToGesturesTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToGesturesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Action someGestureHandler = () => { };
            var serviceException = new Exception(GetRandomString());

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()))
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
            ValueTask listenToGesturesTask =
                this.sceneService.ListenToGesturesAsync(someGestureHandler, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    listenToGesturesTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToGesturesAsync(It.IsAny<Action>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
