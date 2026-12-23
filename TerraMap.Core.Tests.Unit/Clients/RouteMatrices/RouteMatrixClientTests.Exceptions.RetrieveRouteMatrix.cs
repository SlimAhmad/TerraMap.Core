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
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.RouteMatrices
{
    public partial class RouteMatrixClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedRouteMatrixClientValidationException =
                new RouteMatrixClientValidationException(
                    message: "Route matrix client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixClient.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixClientValidationException actualRouteMatrixClientValidationException =
                await Assert.ThrowsAsync<RouteMatrixClientValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixClientValidationException.Should().BeEquivalentTo(
                expectedRouteMatrixClientValidationException);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeMatrixServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedRouteMatrixClientDependencyException =
                new RouteMatrixClientDependencyException(
                    message: "Route matrix client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixClient.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixClientDependencyException actualRouteMatrixClientDependencyException =
                await Assert.ThrowsAsync<RouteMatrixClientDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixClientDependencyException.Should().BeEquivalentTo(
                expectedRouteMatrixClientDependencyException);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeMatrixServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedRouteMatrixClientServiceException =
                new RouteMatrixClientServiceException(
                    message: "Route matrix client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixClient.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixClientServiceException actualRouteMatrixClientServiceException =
                await Assert.ThrowsAsync<RouteMatrixClientServiceException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixClientServiceException.Should().BeEquivalentTo(
                expectedRouteMatrixClientServiceException);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.routeMatrixServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixClient.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
