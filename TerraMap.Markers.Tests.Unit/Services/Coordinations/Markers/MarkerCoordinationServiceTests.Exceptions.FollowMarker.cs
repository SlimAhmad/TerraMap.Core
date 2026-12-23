// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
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
                this.markerCoordinationService.FollowMarkerAsync(someMarkerCamera, someGestureHandler, canceledToken);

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

            this.markerOrchestrationServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMarkerCoordinationException =
                new TimeoutMarkerCoordinationException(
                    message: "Failed marker coordination timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMarkerCoordinationDependencyException =
                new MarkerCoordinationDependencyException(
                    message: "Marker coordination dependency error occurred, contact support.",
                    innerException: timeoutMarkerCoordinationException);

            // when
            ValueTask actualTask =
                this.markerCoordinationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCoordinationDependencyException actualMarkerCoordinationDependencyException =
                await Assert.ThrowsAsync<MarkerCoordinationDependencyException>(actualTask.AsTask);

            // then
            actualMarkerCoordinationDependencyException.Should().BeEquivalentTo(
                expectedMarkerCoordinationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCoordinationDependencyException))),
                        Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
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

            this.markerOrchestrationServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedMarkerCoordinationServiceException =
                new FailedMarkerCoordinationServiceException(
                    message: "Failed marker coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMarkerCoordinationServiceException =
                new MarkerCoordinationServiceException(
                    message: "Marker coordination service error occurred, contact support.",
                    innerException: failedMarkerCoordinationServiceException);

            // when
            ValueTask actualTask =
                this.markerCoordinationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCoordinationServiceException actualMarkerCoordinationServiceException =
                await Assert.ThrowsAsync<MarkerCoordinationServiceException>(actualTask.AsTask);

            // then
            actualMarkerCoordinationServiceException.Should().BeEquivalentTo(
                expectedMarkerCoordinationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCoordinationServiceException))),
                        Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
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

            this.markerOrchestrationServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMarkerCoordinationDependencyValidationException =
                new MarkerCoordinationDependencyValidationException(
                    message: "Marker coordination dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.markerCoordinationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCoordinationDependencyValidationException actualMarkerCoordinationDependencyValidationException =
                await Assert.ThrowsAsync<MarkerCoordinationDependencyValidationException>(actualTask.AsTask);

            // then
            actualMarkerCoordinationDependencyValidationException.Should().BeEquivalentTo(
                expectedMarkerCoordinationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCoordinationDependencyValidationException))),
                        Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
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

            this.markerOrchestrationServiceMock.Setup(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMarkerCoordinationDependencyException =
                new MarkerCoordinationDependencyException(
                    message: "Marker coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.markerCoordinationService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCoordinationDependencyException actualMarkerCoordinationDependencyException =
                await Assert.ThrowsAsync<MarkerCoordinationDependencyException>(actualTask.AsTask);

            // then
            actualMarkerCoordinationDependencyException.Should().BeEquivalentTo(
                expectedMarkerCoordinationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCoordinationDependencyException))),
                        Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.FollowMarkerAsync(someMarkerCamera, someGestureHandler, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
