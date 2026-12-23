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
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.Routes.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Routes
{
    public partial class RouteClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedRouteClientValidationException =
                new RouteClientValidationException(
                    message: "Route client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeClient.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteClientValidationException actualRouteClientValidationException =
                await Assert.ThrowsAsync<RouteClientValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteClientValidationException.Should().BeEquivalentTo(
                expectedRouteClientValidationException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedRouteClientDependencyException =
                new RouteClientDependencyException(
                    message: "Route client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeClient.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteClientDependencyException actualRouteClientDependencyException =
                await Assert.ThrowsAsync<RouteClientDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteClientDependencyException.Should().BeEquivalentTo(
                expectedRouteClientDependencyException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedRouteClientServiceException =
                new RouteClientServiceException(
                    message: "Route client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeClient.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteClientServiceException actualRouteClientServiceException =
                await Assert.ThrowsAsync<RouteClientServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteClientServiceException.Should().BeEquivalentTo(
                expectedRouteClientServiceException);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            RouteRequest someRouteRequest = new Filler<RouteRequest>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeClient.RetrieveRoutesAsync(someRouteRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
