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
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveStyleByTypeIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(MapStyleType.Terrain, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveStyleByTypeTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveStyleByTypeIfMapLibreRejectsChangeAndLogItAsync()
        {
            // given
            string diagnostic = GetRandomString();
            var jsException = new JSException($"Rejected: {diagnostic}\nError: at map");

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllStylesAsync())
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
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    retrieveStyleByTypeTask.AsTask);

            // then
            actualSceneDependencyValidationException.Should().BeEquivalentTo(
                expectedSceneDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyValidationException))),
                        Times.Once);

            VerifyStylesRead();

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(BrowserExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveStyleByTypeIfBrowserFailsAndLogItAsync(
            Exception browserException)
        {
            // given
            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllStylesAsync())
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
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    retrieveStyleByTypeTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            VerifyStylesRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveStyleByTypeIfTimeoutOccursAndLogItAsync()
        {
            // given
            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllStylesAsync())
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
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    retrieveStyleByTypeTask.AsTask);

            // then
            actualSceneDependencyException.Should().BeEquivalentTo(
                expectedSceneDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneDependencyException))),
                        Times.Once);

            VerifyStylesRead();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveStyleByTypeIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllStylesAsync())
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
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(MapStyleType.Terrain, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    retrieveStyleByTypeTask.AsTask);

            // then
            actualSceneServiceException.Should().BeEquivalentTo(
                expectedSceneServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneServiceException))),
                        Times.Once);

            VerifyStylesRead();

            VerifyNoOtherCalls();
        }
    }
}
