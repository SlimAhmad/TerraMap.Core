// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Styles.Models;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToTileRequestsIfCancellationRequestedAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToTileRequestsTask =
                this.sceneService.ListenToTileRequestsAsync(
                    someTileRequestHandler,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToTileRequestsTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnListenToTileRequestsIfMapboxRejectsChangeAndLogItAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            string diagnostic = GetRandomString();
            var mapboxRejectionException = new MapboxRejectionException(diagnostic);

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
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
            ValueTask listenToTileRequestsTask =
                this.sceneService.ListenToTileRequestsAsync(
                    someTileRequestHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    listenToTileRequestsTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToTileRequestsIfMapboxFailsAndLogItAsync()
        {
            // given
            var mapboxException = new MapboxException(GetRandomString());
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();


            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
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
            ValueTask listenToTileRequestsTask =
                this.sceneService.ListenToTileRequestsAsync(
                    someTileRequestHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTileRequestsTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToTileRequestsIfTimeoutOccursAndLogItAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();


            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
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
            ValueTask listenToTileRequestsTask =
                this.sceneService.ListenToTileRequestsAsync(
                    someTileRequestHandler,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    listenToTileRequestsTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToTileRequestsIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            var serviceException = new Exception(GetRandomString());

            this.mapboxBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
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
            ValueTask listenToTileRequestsTask =
                this.sceneService.ListenToTileRequestsAsync(
                    someTileRequestHandler,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    listenToTileRequestsTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
