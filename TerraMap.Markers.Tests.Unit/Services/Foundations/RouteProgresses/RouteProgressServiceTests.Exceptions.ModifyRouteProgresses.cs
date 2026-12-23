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
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyRouteProgressesIfCancellationRequestedAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateMarkers(longitude: 0);
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<RouteProgress>> actualTask =
                this.routeProgressService.ModifyRouteProgressesAsync(someMarkers, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnModifyRouteProgressesIfTimeoutOccursAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateMarkers(longitude: 0);
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.routeProgressBrokerMock.Setup(broker =>
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId))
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
            ValueTask<List<RouteProgress>> actualTask =
                this.routeProgressService.ModifyRouteProgressesAsync(
                    someMarkers,
                    TestContext.Current.CancellationToken);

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
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnModifyRouteProgressesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> someMarkers = CreateMarkers(longitude: 0);
            var serviceException = new Exception(GetRandomString());

            this.routeProgressBrokerMock.Setup(broker =>
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId))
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
            ValueTask<List<RouteProgress>> actualTask =
                this.routeProgressService.ModifyRouteProgressesAsync(
                    someMarkers,
                    TestContext.Current.CancellationToken);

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
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
