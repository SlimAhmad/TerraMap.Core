// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveRouteByMarkerIdIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.routeProgressService.RemoveRouteByMarkerIdAsync(someId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveRouteByMarkerIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.routeProgressBrokerMock.Setup(broker =>
                broker.DeleteRouteProgressByMarkerIdAsync(someId))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutRouteProgressException =
                new TimeoutRouteProgressException(
                    message: "Failed route progress timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteProgressDependencyException =
                new RouteProgressDependencyException(
                    message: "Route progress dependency error occurred, contact support.",
                    innerException: timeoutRouteProgressException);

            // when
            ValueTask actualTask =
                this.routeProgressService.RemoveRouteByMarkerIdAsync(someId, TestContext.Current.CancellationToken);

            RouteProgressDependencyException actualRouteProgressDependencyException =
                await Assert.ThrowsAsync<RouteProgressDependencyException>(actualTask.AsTask);

            // then
            actualRouteProgressDependencyException.Should().BeEquivalentTo(
                expectedRouteProgressDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProgressDependencyException))),
                        Times.Once);

            this.routeProgressBrokerMock.Verify(broker =>
                broker.DeleteRouteProgressByMarkerIdAsync(someId),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveRouteByMarkerIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());

            this.routeProgressBrokerMock.Setup(broker =>
                broker.DeleteRouteProgressByMarkerIdAsync(someId))
                    .ThrowsAsync(serviceException);

            var failedRouteProgressServiceException =
                new FailedRouteProgressServiceException(
                    message: "Failed route progress service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteProgressServiceException =
                new RouteProgressServiceException(
                    message: "Route progress service error occurred, contact support.",
                    innerException: failedRouteProgressServiceException);

            // when
            ValueTask actualTask =
                this.routeProgressService.RemoveRouteByMarkerIdAsync(someId, TestContext.Current.CancellationToken);

            RouteProgressServiceException actualRouteProgressServiceException =
                await Assert.ThrowsAsync<RouteProgressServiceException>(actualTask.AsTask);

            // then
            actualRouteProgressServiceException.Should().BeEquivalentTo(
                expectedRouteProgressServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProgressServiceException))),
                        Times.Once);

            this.routeProgressBrokerMock.Verify(broker =>
                broker.DeleteRouteProgressByMarkerIdAsync(someId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
