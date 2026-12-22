// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToCameraChangesIfCancellationRequestedAsync()
        {
            // given
            Action<MapCamera> someCameraChangeHandler = _ => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToCameraChangesTask =
                this.sceneService.ListenToCameraChangesAsync(someCameraChangeHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToCameraChangesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnListenToCameraChangesIfMapboxRejectsChangeAndLogItAsync()
        {
            // given
            Action<MapCamera> someCameraChangeHandler = _ => { };
            string diagnostic = GetRandomString();
            var mapboxRejectionException = new MapboxRejectionException(diagnostic);

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()))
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
            ValueTask listenToCameraChangesTask =
                this.sceneService.ListenToCameraChangesAsync(
                    someCameraChangeHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    listenToCameraChangesTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToCameraChangesIfMapboxFailsAndLogItAsync()
        {
            // given
            var mapboxException = new MapboxException(GetRandomString());
            Action<MapCamera> someCameraChangeHandler = _ => { };

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()))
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
            ValueTask listenToCameraChangesTask =
                this.sceneService.ListenToCameraChangesAsync(
                    someCameraChangeHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToCameraChangesTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToCameraChangesIfTimeoutOccursAndLogItAsync()
        {
            // given
            Action<MapCamera> someCameraChangeHandler = _ => { };

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()))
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
            ValueTask listenToCameraChangesTask =
                this.sceneService.ListenToCameraChangesAsync(
                    someCameraChangeHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToCameraChangesTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToCameraChangesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Action<MapCamera> someCameraChangeHandler = _ => { };
            var serviceException = new Exception(GetRandomString());

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()))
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
            ValueTask listenToCameraChangesTask =
                this.sceneService.ListenToCameraChangesAsync(
                    someCameraChangeHandler,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    listenToCameraChangesTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToCameraChangesAsync(It.IsAny<Action<MapCamera>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
