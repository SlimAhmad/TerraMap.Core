// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Mapbox.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToGesturesIfCancellationRequestedAsync()
        {
            // given
            Action someGestureHandler = () => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToGesturesTask =
                this.mapOrchestrationService.ListenToGesturesAsync(
                    someGestureHandler,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToGesturesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnListenToGesturesIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Action someGestureHandler = () => { };

            this.sceneServiceMock.Setup(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask listenToGesturesTask =
                this.mapOrchestrationService.ListenToGesturesAsync(
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    listenToGesturesTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnListenToGesturesIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Action someGestureHandler = () => { };

            this.sceneServiceMock.Setup(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask listenToGesturesTask =
                this.mapOrchestrationService.ListenToGesturesAsync(
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    listenToGesturesTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToGesturesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Action someGestureHandler = () => { };
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()))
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
            ValueTask listenToGesturesTask =
                this.mapOrchestrationService.ListenToGesturesAsync(
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    listenToGesturesTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToGesturesAsync(someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
