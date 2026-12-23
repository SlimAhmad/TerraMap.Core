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
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveIsAnimatedIfCancellationRequestedAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<bool> actualTask =
                this.markerLayerService.RetrieveIsAnimatedAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIsAnimatedIfTimeoutOccursAndLogItAsync()
        {
            // given
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMarkerLayerException =
                new TimeoutMarkerLayerException(
                    message: "Failed marker layer timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMarkerLayerDependencyException =
                new MarkerLayerDependencyException(
                    message: "Marker layer dependency error occurred, contact support.",
                    innerException: timeoutMarkerLayerException);

            // when
            ValueTask<bool> actualTask =
                this.markerLayerService.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken);

            MarkerLayerDependencyException actualMarkerLayerDependencyException =
                await Assert.ThrowsAsync<MarkerLayerDependencyException>(actualTask.AsTask);

            // then
            actualMarkerLayerDependencyException.Should().BeEquivalentTo(
                expectedMarkerLayerDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.SelectIsAnimatedAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIsAnimatedIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ThrowsAsync(serviceException);

            var failedMarkerLayerServiceException =
                new FailedMarkerLayerServiceException(
                    message: "Failed marker layer service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMarkerLayerServiceException =
                new MarkerLayerServiceException(
                    message: "Marker layer service error occurred, contact support.",
                    innerException: failedMarkerLayerServiceException);

            // when
            ValueTask<bool> actualTask =
                this.markerLayerService.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken);

            MarkerLayerServiceException actualMarkerLayerServiceException =
                await Assert.ThrowsAsync<MarkerLayerServiceException>(actualTask.AsTask);

            // then
            actualMarkerLayerServiceException.Should().BeEquivalentTo(
                expectedMarkerLayerServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerServiceException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.SelectIsAnimatedAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIsAnimatedIfMapRefusesAndLogItAsync()
        {
            // given
            var rendererException = new RendererValidationException();

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ThrowsAsync(rendererException);

            var invalidMarkerLayerDependencyException =
                new InvalidMarkerLayerDependencyException(
                    message: "The map refused the markers, fix the errors and try again.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedMarkerLayerDependencyValidationException =
                new MarkerLayerDependencyValidationException(
                    message: "Marker layer dependency validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerLayerDependencyException);

            // when
            ValueTask<bool> actualTask =
                this.markerLayerService.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken);

            MarkerLayerDependencyValidationException actualMarkerLayerDependencyValidationException =
                await Assert.ThrowsAsync<MarkerLayerDependencyValidationException>(actualTask.AsTask);

            // then
            actualMarkerLayerDependencyValidationException.Should().BeEquivalentTo(
                expectedMarkerLayerDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerDependencyValidationException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.SelectIsAnimatedAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(RendererDependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIsAnimatedIfMapFailsAndLogItAsync(
            Exception rendererException)
        {
            // given

            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ThrowsAsync(rendererException);

            var failedMarkerLayerDependencyException =
                new FailedMarkerLayerDependencyException(
                    message: "Failed marker layer dependency error occurred, contact support.",
                    innerException: rendererException,
                    data: rendererException.Data);

            var expectedMarkerLayerDependencyException =
                new MarkerLayerDependencyException(
                    message: "Marker layer dependency error occurred, contact support.",
                    innerException: failedMarkerLayerDependencyException);

            // when
            ValueTask<bool> actualTask =
                this.markerLayerService.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken);

            MarkerLayerDependencyException actualMarkerLayerDependencyException =
                await Assert.ThrowsAsync<MarkerLayerDependencyException>(actualTask.AsTask);

            // then
            actualMarkerLayerDependencyException.Should().BeEquivalentTo(
                expectedMarkerLayerDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerDependencyException))),
                        Times.Once);

            this.mapBrokerMock.Verify(broker =>
                broker.SelectIsAnimatedAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
