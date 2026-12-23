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
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnFollowMarkerIfCancellationRequestedAsync()
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            Action someGestureHandler = () => { };
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(someMarkerCamera, someGestureHandler, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnFollowMarkerIfTimeoutOccursAndLogItAsync()
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            Action someGestureHandler = () => { };
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.mapBrokerMock.Setup(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMarkerCameraException =
                new TimeoutMarkerCameraException(
                    message: "Failed marker camera timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMarkerCameraDependencyException =
                new MarkerCameraDependencyException(
                    message: "Marker camera dependency error occurred, contact support.",
                    innerException: timeoutMarkerCameraException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraDependencyException actualMarkerCameraDependencyException =
                await Assert.ThrowsAsync<MarkerCameraDependencyException>(actualTask.AsTask);

            // then
            actualMarkerCameraDependencyException.Should().BeEquivalentTo(
                expectedMarkerCameraDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnFollowMarkerIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            Action someGestureHandler = () => { };
            var serviceException = new Exception(GetRandomString());

            this.mapBrokerMock.Setup(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera))
                    .ThrowsAsync(serviceException);

            var failedMarkerCameraServiceException =
                new FailedMarkerCameraServiceException(
                    message: "Failed marker camera service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMarkerCameraServiceException =
                new MarkerCameraServiceException(
                    message: "Marker camera service error occurred, contact support.",
                    innerException: failedMarkerCameraServiceException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraServiceException actualMarkerCameraServiceException =
                await Assert.ThrowsAsync<MarkerCameraServiceException>(actualTask.AsTask);

            // then
            actualMarkerCameraServiceException.Should().BeEquivalentTo(
                expectedMarkerCameraServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraServiceException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnFollowMarkerIfMapRefusesAndLogItAsync()
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            Action someGestureHandler = () => { };
            var rendererException = new RendererValidationException();

            this.mapBrokerMock.Setup(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera))
                    .ThrowsAsync(rendererException);

            var invalidMarkerCameraDependencyException =
                new InvalidMarkerCameraDependencyException(
                    message: "The map refused the camera, fix the errors and try again.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedMarkerCameraDependencyValidationException =
                new MarkerCameraDependencyValidationException(
                    message: "Marker camera dependency validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerCameraDependencyException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraDependencyValidationException actualMarkerCameraDependencyValidationException =
                await Assert.ThrowsAsync<MarkerCameraDependencyValidationException>(actualTask.AsTask);

            // then
            actualMarkerCameraDependencyValidationException.Should().BeEquivalentTo(
                expectedMarkerCameraDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraDependencyValidationException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(RendererDependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnFollowMarkerIfMapFailsAndLogItAsync(
            Exception rendererException)
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            Action someGestureHandler = () => { };

            this.mapBrokerMock.Setup(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera))
                    .ThrowsAsync(rendererException);

            var failedMarkerCameraDependencyException =
                new FailedMarkerCameraDependencyException(
                    message: "Failed marker camera dependency error occurred, contact support.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedMarkerCameraDependencyException =
                new MarkerCameraDependencyException(
                    message: "Marker camera dependency error occurred, contact support.",
                    innerException: failedMarkerCameraDependencyException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraDependencyException actualMarkerCameraDependencyException =
                await Assert.ThrowsAsync<MarkerCameraDependencyException>(actualTask.AsTask);

            // then
            actualMarkerCameraDependencyException.Should().BeEquivalentTo(
                expectedMarkerCameraDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateMarkerCameraAsync(someMarkerCamera),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
