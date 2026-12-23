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
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnFollowMarkerIfCancellationRequestedAsync()
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            Action someGestureHandler = () => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.markerOrchestrationService.FollowMarkerAsync(someMarkerCamera, someGestureHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnFollowMarkerIfTimeoutOccursAndLogItAsync()
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            Action someGestureHandler = () => { };
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.markerCameraServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMarkerOrchestrationException =
                new TimeoutMarkerOrchestrationException(
                    message: "Failed marker orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMarkerOrchestrationDependencyException =
                new MarkerOrchestrationDependencyException(
                    message: "Marker orchestration dependency error occurred, contact support.",
                    innerException: timeoutMarkerOrchestrationException);

            // when
            ValueTask actualTask =
                this.markerOrchestrationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerOrchestrationDependencyException actualMarkerOrchestrationDependencyException =
                await Assert.ThrowsAsync<MarkerOrchestrationDependencyException>(actualTask.AsTask);

            // then
            actualMarkerOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMarkerOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerOrchestrationDependencyException))),
                        Times.Once);

            this.markerCameraServiceMock.Verify(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnFollowMarkerIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            Action someGestureHandler = () => { };
            var serviceException = new Exception(GetRandomString());

            this.markerCameraServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedMarkerOrchestrationServiceException =
                new FailedMarkerOrchestrationServiceException(
                    message: "Failed marker orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMarkerOrchestrationServiceException =
                new MarkerOrchestrationServiceException(
                    message: "Marker orchestration service error occurred, contact support.",
                    innerException: failedMarkerOrchestrationServiceException);

            // when
            ValueTask actualTask =
                this.markerOrchestrationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerOrchestrationServiceException actualMarkerOrchestrationServiceException =
                await Assert.ThrowsAsync<MarkerOrchestrationServiceException>(actualTask.AsTask);

            // then
            actualMarkerOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMarkerOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerOrchestrationServiceException))),
                        Times.Once);

            this.markerCameraServiceMock.Verify(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnFollowMarkerIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            Action someGestureHandler = () => { };

            this.markerCameraServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMarkerOrchestrationDependencyValidationException =
                new MarkerOrchestrationDependencyValidationException(
                    message: "Marker orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.markerOrchestrationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerOrchestrationDependencyValidationException actualMarkerOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MarkerOrchestrationDependencyValidationException>(actualTask.AsTask);

            // then
            actualMarkerOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMarkerOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerOrchestrationDependencyValidationException))),
                        Times.Once);

            this.markerCameraServiceMock.Verify(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnFollowMarkerIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            Action someGestureHandler = () => { };

            this.markerCameraServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMarkerOrchestrationDependencyException =
                new MarkerOrchestrationDependencyException(
                    message: "Marker orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.markerOrchestrationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerOrchestrationDependencyException actualMarkerOrchestrationDependencyException =
                await Assert.ThrowsAsync<MarkerOrchestrationDependencyException>(actualTask.AsTask);

            // then
            actualMarkerOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMarkerOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerOrchestrationDependencyException))),
                        Times.Once);

            this.markerCameraServiceMock.Verify(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
