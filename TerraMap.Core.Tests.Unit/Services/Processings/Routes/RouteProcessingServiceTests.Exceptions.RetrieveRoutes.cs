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
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var expectedRouteProcessingDependencyValidationException =
                new RouteProcessingDependencyValidationException(
                    message: "Route processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyValidationException actualRouteProcessingDependencyValidationException =
                await Assert.ThrowsAsync<RouteProcessingDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteProcessingDependencyValidationException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var expectedRouteProcessingDependencyException =
                new RouteProcessingDependencyException(
                    message: "Route processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyException actualRouteProcessingDependencyException =
                await Assert.ThrowsAsync<RouteProcessingDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteProcessingDependencyException.Should().BeEquivalentTo(
                expectedRouteProcessingDependencyException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutRouteProcessingException =
                new TimeoutRouteProcessingException(
                    message: "Failed route processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteProcessingDependencyException =
                new RouteProcessingDependencyException(
                    message: "Route processing dependency error occurred, contact support.",
                    innerException: timeoutRouteProcessingException);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingDependencyException actualRouteProcessingDependencyException =
                await Assert.ThrowsAsync<RouteProcessingDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteProcessingDependencyException.Should().BeEquivalentTo(
                expectedRouteProcessingDependencyException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedRouteProcessingServiceException =
                new FailedRouteProcessingServiceException(
                    message: "Failed route processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteProcessingServiceException =
                new RouteProcessingServiceException(
                    message: "Route processing service error occurred, contact support.",
                    innerException: failedRouteProcessingServiceException);

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeProcessingService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteProcessingServiceException actualRouteProcessingServiceException =
                await Assert.ThrowsAsync<RouteProcessingServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteProcessingServiceException.Should().BeEquivalentTo(
                expectedRouteProcessingServiceException);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
