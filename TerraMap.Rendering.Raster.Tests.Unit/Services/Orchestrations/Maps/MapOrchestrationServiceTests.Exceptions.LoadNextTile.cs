// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnLoadNextTileIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<bool> loadNextTileTask =
                this.mapOrchestrationService.LoadNextTileAsync(_ => { }, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(loadNextTileTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnLoadNextTileIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask<bool> loadNextTileTask =
                this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    loadNextTileTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnLoadNextTileIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<bool> loadNextTileTask =
                this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    loadNextTileTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnLoadNextTileIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()))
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
            ValueTask<bool> loadNextTileTask =
                this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    loadNextTileTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
