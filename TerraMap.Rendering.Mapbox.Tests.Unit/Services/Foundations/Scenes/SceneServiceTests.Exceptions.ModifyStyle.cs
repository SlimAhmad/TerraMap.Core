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
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyStyleIfCancellationRequestedAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyStyleTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnModifyStyleIfMapboxRejectsChangeAndLogItAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();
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
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnModifyStyleIfMapboxFailsAndLogItAsync()
        {
            // given
            var mapboxException = new MapboxException(GetRandomString());
            SceneStyle someSceneStyle = CreateRandomSceneStyle();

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
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnModifyStyleIfTimeoutOccursAndLogItAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();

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
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyStyleTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnModifyStyleIfServiceErrorOccursAndLogItAsync()
        {
            // given
            SceneStyle someSceneStyle = CreateRandomSceneStyle();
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
            ValueTask modifyStyleTask =
                this.sceneService.ModifyStyleAsync(someSceneStyle, TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyStyleTask.AsTask);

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
