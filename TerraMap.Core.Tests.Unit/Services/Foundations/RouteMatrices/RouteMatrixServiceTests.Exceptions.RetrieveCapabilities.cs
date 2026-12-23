// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveCapabilitiesAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteMatrixCapabilities> retrieveCapabilitiesTask =
                this.routeMatrixService.RetrieveRouteMatrixCapabilitiesAsync(cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveCapabilitiesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveCapabilitiesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            var failedRouteMatrixServiceException =
                new FailedRouteMatrixServiceException(
                    message: "Failed route matrix service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteMatrixServiceException =
                new RouteMatrixServiceException(
                    message: "Route matrix service error occurred, contact support.",
                    innerException: failedRouteMatrixServiceException);

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrixCapabilities> retrieveCapabilitiesTask =
                this.routeMatrixService.RetrieveRouteMatrixCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            RouteMatrixServiceException actualRouteMatrixServiceException =
                await Assert.ThrowsAsync<RouteMatrixServiceException>(
                    retrieveCapabilitiesTask.AsTask);

            // then
            actualRouteMatrixServiceException.Should().BeEquivalentTo(
                expectedRouteMatrixServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
