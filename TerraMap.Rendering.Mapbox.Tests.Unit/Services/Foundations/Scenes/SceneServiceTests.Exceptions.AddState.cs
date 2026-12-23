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
        public async Task ShouldThrowOperationCanceledExceptionOnAddStateIfCancellationRequestedAsync()
        {
            // given
            MapState someMapState = CreateRandomMapState();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addStateTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddStateIfMapboxRejectsChangeAndLogItAsync()
        {
            // given
            MapState someMapState = CreateRandomMapState();
            string diagnostic = GetRandomString();
            var mapboxRejectionException = new MapboxRejectionException(diagnostic);

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    addStateTask.AsTask);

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

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddStateIfMapboxFailsAndLogItAsync()
        {
            // given
            var mapboxException = new MapboxException(GetRandomString());
            MapState someMapState = CreateRandomMapState();

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnAddStateIfConnectionIsMissingAndLogItAsync()
        {
            // given
            var mapboxConnectionException = new MapboxConnectionException(GetRandomString());
            MapState someMapState = CreateRandomMapState();

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ThrowsAsync(mapboxConnectionException);

            var disconnectedSceneException =
                new DisconnectedSceneException(
                    message: "The map can't load without an internet connection.",
                    innerException: mapboxConnectionException,
                    data: mapboxConnectionException.Data);

            var expectedSceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: disconnectedSceneException);

            // when
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnAddStateIfTimeoutOccursAndLogItAsync()
        {
            // given
            MapState someMapState = CreateRandomMapState();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapboxBrokerMock.Setup(broker =>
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
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    addStateTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnAddStateIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MapState someMapState = CreateRandomMapState();
            var serviceException = new Exception(GetRandomString());

            this.mapboxBrokerMock.Setup(broker =>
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
            ValueTask addStateTask =
                this.sceneService.AddStateAsync(someMapState, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    addStateTask.AsTask);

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
