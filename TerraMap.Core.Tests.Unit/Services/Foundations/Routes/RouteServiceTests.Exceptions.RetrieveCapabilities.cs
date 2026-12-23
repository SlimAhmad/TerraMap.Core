// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveCapabilitiesAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteCapabilities> retrieveCapabilitiesTask =
                this.routeService.RetrieveRouteCapabilitiesAsync(cancelledToken);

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

            var failedRouteServiceException =
                new FailedRouteServiceException(
                    message: "Failed route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteServiceException =
                new RouteServiceException(
                    message: "Route service error occurred, contact support.",
                    innerException: failedRouteServiceException);

            this.routeBrokerMock.Setup(broker =>
                broker.GetRouteCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteCapabilities> retrieveCapabilitiesTask =
                this.routeService.RetrieveRouteCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            RouteServiceException actualRouteServiceException =
                await Assert.ThrowsAsync<RouteServiceException>(
                    retrieveCapabilitiesTask.AsTask);

            // then
            actualRouteServiceException.Should().BeEquivalentTo(
                expectedRouteServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
