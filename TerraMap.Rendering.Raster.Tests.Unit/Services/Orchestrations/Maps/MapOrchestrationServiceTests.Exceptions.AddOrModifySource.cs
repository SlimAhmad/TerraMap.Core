// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifySourceIfCancellationRequestedAsync()
        {
            // given
            var someMapSource = new MapSource();
            someMapSource.Type = MapSourceType.Features;
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifySourceTask =
                this.mapOrchestrationService.AddOrModifySourceAsync(
                    someMapSource,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifySourceTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnAddOrModifySourceIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            var someMapSource = new MapSource();
            someMapSource.Type = MapSourceType.Features;

            this.sceneServiceMock.Setup(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask addOrModifySourceTask =
                this.mapOrchestrationService.AddOrModifySourceAsync(
                    someMapSource,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    addOrModifySourceTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifySourceIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someMapSource = new MapSource();
            someMapSource.Type = MapSourceType.Features;

            this.sceneServiceMock.Setup(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask addOrModifySourceTask =
                this.mapOrchestrationService.AddOrModifySourceAsync(
                    someMapSource,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    addOrModifySourceTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifySourceIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            var someMapSource = new MapSource();
            someMapSource.Type = MapSourceType.Features;
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()))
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
            ValueTask addOrModifySourceTask =
                this.mapOrchestrationService.AddOrModifySourceAsync(
                    someMapSource,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    addOrModifySourceTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.AddOrModifySourceAsync(It.IsAny<SceneSource>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
