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
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveMarkerByIdIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.markerMovementService.RemoveMarkerByIdAsync(someId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveMarkerByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.markerMovementBrokerMock.Setup(broker =>
                broker.DeleteMarkerMovementByIdAsync(someId))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMarkerMovementException =
                new TimeoutMarkerMovementException(
                    message: "Failed marker movement timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMarkerMovementDependencyException =
                new MarkerMovementDependencyException(
                    message: "Marker movement dependency error occurred, contact support.",
                    innerException: timeoutMarkerMovementException);

            // when
            ValueTask actualTask =
                this.markerMovementService.RemoveMarkerByIdAsync(someId, TestContext.Current.CancellationToken);

            MarkerMovementDependencyException actualMarkerMovementDependencyException =
                await Assert.ThrowsAsync<MarkerMovementDependencyException>(actualTask.AsTask);

            // then
            actualMarkerMovementDependencyException.Should().BeEquivalentTo(
                expectedMarkerMovementDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerMovementDependencyException))),
                        Times.Once);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.DeleteMarkerMovementByIdAsync(someId),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveMarkerByIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());

            this.markerMovementBrokerMock.Setup(broker =>
                broker.DeleteMarkerMovementByIdAsync(someId))
                    .ThrowsAsync(serviceException);

            var failedMarkerMovementServiceException =
                new FailedMarkerMovementServiceException(
                    message: "Failed marker movement service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMarkerMovementServiceException =
                new MarkerMovementServiceException(
                    message: "Marker movement service error occurred, contact support.",
                    innerException: failedMarkerMovementServiceException);

            // when
            ValueTask actualTask =
                this.markerMovementService.RemoveMarkerByIdAsync(someId, TestContext.Current.CancellationToken);

            MarkerMovementServiceException actualMarkerMovementServiceException =
                await Assert.ThrowsAsync<MarkerMovementServiceException>(actualTask.AsTask);

            // then
            actualMarkerMovementServiceException.Should().BeEquivalentTo(
                expectedMarkerMovementServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerMovementServiceException))),
                        Times.Once);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.DeleteMarkerMovementByIdAsync(someId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
