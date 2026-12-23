// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.JSInterop;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyFeaturesIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyFeaturesTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyFeaturesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnModifyFeaturesIfMapLibreRejectsChangeAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();
            string diagnostic = GetRandomString();
            var jsException = new JSException($"Rejected: {diagnostic}\nError: at map");

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask modifyFeaturesTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            SceneDependencyValidationException actualSceneDependencyValidationException =
                await Assert.ThrowsAsync<SceneDependencyValidationException>(
                    modifyFeaturesTask.AsTask);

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
        [MemberData(nameof(BrowserExceptions))]
        public async Task ShouldThrowDependencyExceptionOnModifyFeaturesIfBrowserFailsAndLogItAsync(
            Exception browserException)
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();

            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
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
            ValueTask modifyFeaturesTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyFeaturesTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnModifyFeaturesIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.webMapBrokerMock.Setup(broker =>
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
            ValueTask modifyFeaturesTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            SceneDependencyException actualSceneDependencyException =
                await Assert.ThrowsAsync<SceneDependencyException>(
                    modifyFeaturesTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnModifyFeaturesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<MapFeature> someMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition someFeatureTransition = CreateRandomFeatureTransition();
            var serviceException = new Exception(GetRandomString());

            this.webMapBrokerMock.Setup(broker =>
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
            ValueTask modifyFeaturesTask =
                this.sceneService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            SceneServiceException actualSceneServiceException =
                await Assert.ThrowsAsync<SceneServiceException>(
                    modifyFeaturesTask.AsTask);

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
