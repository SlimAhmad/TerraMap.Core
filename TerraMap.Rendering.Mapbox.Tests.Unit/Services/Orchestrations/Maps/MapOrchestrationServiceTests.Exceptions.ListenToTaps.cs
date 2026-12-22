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
using TerraMap.Rendering.Mapbox.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnListenToTapsIfCancellationRequestedAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask listenToTapsTask =
                this.mapOrchestrationService.ListenToTapsAsync(
                    someTapHandler,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(listenToTapsTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnListenToTapsIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;

            this.sceneServiceMock.Setup(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask listenToTapsTask =
                this.mapOrchestrationService.ListenToTapsAsync(
                    someTapHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    listenToTapsTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnListenToTapsIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;

            this.sceneServiceMock.Setup(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask listenToTapsTask =
                this.mapOrchestrationService.ListenToTapsAsync(
                    someTapHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    listenToTapsTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnListenToTapsIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> someTapHandler = _ => ValueTask.CompletedTask;
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()))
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
            ValueTask listenToTapsTask =
                this.mapOrchestrationService.ListenToTapsAsync(
                    someTapHandler,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    listenToTapsTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.ListenToTapsAsync(someTapHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
