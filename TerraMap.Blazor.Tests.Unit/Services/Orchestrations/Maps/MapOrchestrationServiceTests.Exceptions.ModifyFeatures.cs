// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyFeaturesIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var someMapFeatures = new List<MapFeature>();
            var someFeatureTransition = new FeatureTransition();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask modifyFeaturesTask =
                this.mapOrchestrationService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyFeaturesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnModifyFeaturesIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            string someId = GetRandomString();
            var someMapFeatures = new List<MapFeature>();
            var someFeatureTransition = new FeatureTransition();

            this.sceneServiceMock.Setup(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask modifyFeaturesTask =
                this.mapOrchestrationService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    modifyFeaturesTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnModifyFeaturesIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();
            var someMapFeatures = new List<MapFeature>();
            var someFeatureTransition = new FeatureTransition();

            this.sceneServiceMock.Setup(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask modifyFeaturesTask =
                this.mapOrchestrationService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    modifyFeaturesTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyFeaturesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var someMapFeatures = new List<MapFeature>();
            var someFeatureTransition = new FeatureTransition();
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedMapOrchestrationServiceException =
                new FailedMapOrchestrationServiceException(
                    message: "Failed map orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapOrchestrationServiceException =
                new MapOrchestrationServiceException(
                    message: "Map orchestration service error occurred, contact support.",
                    innerException: failedMapOrchestrationServiceException);

            // when
            ValueTask modifyFeaturesTask =
                this.mapOrchestrationService.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    modifyFeaturesTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyFeaturesAsync(
                    someId,
                    someMapFeatures,
                    someFeatureTransition,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
