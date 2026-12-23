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
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using ScreenPoint = TerraMap.Abstractions.Maps.ScreenPoint;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyCameraByRotationIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyCameraByRotationTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(Status.InvalidArgument)]
        [InlineData(Status.NotFound)]
        [InlineData(Status.AlreadyExists)]
        public async Task
            ShouldThrowDependencyValidationExceptionOnModifyCameraByRotationIfMapLibreRejectsChangeAndLogItAsync(
            Status status)
        {
            // given
            var maplibreException = new MaplibreException(status, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    modifyCameraByRotationTask.AsTask);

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
        [MemberData(nameof(CriticalExceptions))]
        public async Task
            ShouldThrowCriticalDependencyExceptionOnModifyCameraByRotationIfMapLibreIsNotAvailableAndLogItAsync(
            Exception criticalException)
        {
            // given
            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyCameraByRotationTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            VerifyMapIsCreatedRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnModifyCameraByRotationIfMapLibreFailsAndLogItAsync()
        {
            // given
            var maplibreException = new MaplibreException(Status.NativeError, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyCameraByRotationTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnModifyCameraByRotationIfTimeoutOccursAndLogItAsync()
        {
            // given
            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapLibreBrokerMock.Setup(broker =>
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyCameraByRotationTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnModifyCameraByRotationIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.sceneService.ModifyCameraByRotationAsync(
                    new ScreenPoint(X: 1, Y: 1),
                    bearingDelta: 1,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyCameraByRotationTask.AsTask);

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
