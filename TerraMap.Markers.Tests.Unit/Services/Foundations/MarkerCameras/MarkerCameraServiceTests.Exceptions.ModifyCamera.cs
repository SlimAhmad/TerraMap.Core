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
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyCameraIfCancellationRequestedAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = [CreateRandomMarker()];
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.markerCameraService.ModifyCameraAsync(someMarkers, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnModifyCameraIfTimeoutOccursAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = [CreateRandomMarker()];
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.mapBrokerMock.Setup(broker =>
                broker.SelectMarkerCameraAsync())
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
                this.markerCameraService.ModifyCameraAsync(someMarkers, TestContext.Current.CancellationToken);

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
                broker.SelectMarkerCameraAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyCameraIfServiceErrorOccursAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = [CreateRandomMarker()];
            var serviceException = new Exception(GetRandomString());

            this.mapBrokerMock.Setup(broker =>
                broker.SelectMarkerCameraAsync())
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
                this.markerCameraService.ModifyCameraAsync(someMarkers, TestContext.Current.CancellationToken);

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
                broker.SelectMarkerCameraAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyCameraIfMapRefusesAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = [CreateRandomMarker()];
            var rendererException = new RendererValidationException();

            this.mapBrokerMock.Setup(broker =>
                broker.SelectMarkerCameraAsync())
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
                this.markerCameraService.ModifyCameraAsync(someMarkers, TestContext.Current.CancellationToken);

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
                broker.SelectMarkerCameraAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(RendererDependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnModifyCameraIfMapFailsAndLogItAsync(
            Exception rendererException)
        {
            // given
            List<MarkerAnnotation> someMarkers = [CreateRandomMarker()];

            this.mapBrokerMock.Setup(broker =>
                broker.SelectMarkerCameraAsync())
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
                this.markerCameraService.ModifyCameraAsync(someMarkers, TestContext.Current.CancellationToken);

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
                broker.SelectMarkerCameraAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
