// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Maplibre.NativeFfi;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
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

        [Theory]
        [InlineData(Status.InvalidArgument)]
        [InlineData(Status.NotFound)]
        [InlineData(Status.AlreadyExists)]
        public async Task
            ShouldThrowDependencyValidationExceptionOnListenToTileRequestsIfMapLibreRejectsChangeAndLogItAsync(
            Status status)
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            var maplibreException = new MaplibreException(status, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
                    .ThrowsAsync(maplibreException);

            var rejectedSceneException =
                new RejectedSceneException(
                    message: $"MapLibre rejected the change: {maplibreException.Diagnostic}",
                    innerException: maplibreException,
                    data: maplibreException.Data);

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

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalExceptions))]
        public async Task
            ShouldThrowCriticalDependencyExceptionOnListenToTileRequestsIfMapLibreIsNotAvailableAndLogItAsync(
            Exception criticalException)
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
                    .ThrowsAsync(criticalException);

            var failedSceneDependencyException =
                new FailedSceneDependencyException(
                    message: "Failed scene dependency error occurred, contact support.",
                    innerException: criticalException,
                    data: criticalException.Data);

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
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnListenToTileRequestsIfMapLibreFailsAndLogItAsync()
        {
            // given
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> someTileRequestHandler =
                async (_, _) => new SceneTileResponse();

            var maplibreException = new MaplibreException(Status.NativeError, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()))
                    .ThrowsAsync(maplibreException);

            var failedSceneDependencyException =
                new FailedSceneDependencyException(
                    message: "Failed scene dependency error occurred, contact support.",
                    innerException: maplibreException,
                    data: maplibreException.Data);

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

            this.mapLibreBrokerMock.Verify(broker =>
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

            this.mapLibreBrokerMock.Setup(broker =>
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

            this.mapLibreBrokerMock.Verify(broker =>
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

            this.mapLibreBrokerMock.Setup(broker =>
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

            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
