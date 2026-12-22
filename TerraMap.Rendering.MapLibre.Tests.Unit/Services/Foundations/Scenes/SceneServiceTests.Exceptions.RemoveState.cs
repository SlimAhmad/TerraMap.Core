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

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveStateIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(removeStateTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(Status.InvalidArgument)]
        [InlineData(Status.NotFound)]
        [InlineData(Status.AlreadyExists)]
        public async Task ShouldThrowDependencyValidationExceptionOnRemoveStateIfMapLibreRejectsChangeAndLogItAsync(
            Status status)
        {
            // given
            var maplibreException = new MaplibreException(status, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync())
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
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    removeStateTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRemoveStateIfMapLibreIsNotAvailableAndLogItAsync(
            Exception criticalException)
        {
            // given
            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync())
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
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    removeStateTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveStateIfMapLibreFailsAndLogItAsync()
        {
            // given
            var maplibreException = new MaplibreException(Status.NativeError, GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync())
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
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    removeStateTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveStateIfTimeoutOccursAndLogItAsync()
        {
            // given
            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync())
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
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    removeStateTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveStateIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.mapLibreBrokerMock.Setup(broker =>
                broker.DeleteMapAsync())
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
            ValueTask removeStateTask =
                this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    removeStateTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
