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
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyCameraByRotationIfCancellationRequestedAsync()
        {
            // given
            var someScreenPoint = new ScreenPoint(X: 1, Y: 2);
            double someBearingDelta = 3;
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.mapOrchestrationService.ModifyCameraByRotationAsync(
                    someScreenPoint,
                    someBearingDelta,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(modifyCameraByRotationTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnModifyCameraByRotationIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            var someScreenPoint = new ScreenPoint(X: 1, Y: 2);
            double someBearingDelta = 3;

            this.sceneServiceMock.Setup(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.mapOrchestrationService.ModifyCameraByRotationAsync(
                    someScreenPoint,
                    someBearingDelta,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    modifyCameraByRotationTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnModifyCameraByRotationIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someScreenPoint = new ScreenPoint(X: 1, Y: 2);
            double someBearingDelta = 3;

            this.sceneServiceMock.Setup(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.mapOrchestrationService.ModifyCameraByRotationAsync(
                    someScreenPoint,
                    someBearingDelta,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    modifyCameraByRotationTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyCameraByRotationIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            var someScreenPoint = new ScreenPoint(X: 1, Y: 2);
            double someBearingDelta = 3;
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()))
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
            ValueTask<MapCamera> modifyCameraByRotationTask =
                this.mapOrchestrationService.ModifyCameraByRotationAsync(
                    someScreenPoint,
                    someBearingDelta,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    modifyCameraByRotationTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ModifyCameraByRotationAsync(someScreenPoint, someBearingDelta, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
