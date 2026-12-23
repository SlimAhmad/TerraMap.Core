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
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();
            var providerException = new FakeRouteProviderValidationException(GetRandomString());

            var rejectedRouteException =
                new RejectedRouteException(
                    message: "Route request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedRouteDependencyValidationException =
                new RouteDependencyValidationException(
                    message: "Route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedRouteException);

            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteDependencyValidationException actualRouteDependencyValidationException =
                await Assert.ThrowsAsync<RouteDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteDependencyValidationException))),
                        Times.Once);

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var failedRouteDependencyException =
                new FailedRouteDependencyException(
                    message: "Failed route dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedRouteDependencyException =
                new RouteDependencyException(
                    message: "Route dependency error occurred, contact support.",
                    innerException: failedRouteDependencyException);

            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteDependencyException actualRouteDependencyException =
                await Assert.ThrowsAsync<RouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteDependencyException.Should().BeEquivalentTo(
                expectedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteDependencyException))),
                        Times.Once);

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutRouteException =
                new TimeoutRouteException(
                    message: "Failed route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteDependencyException =
                new RouteDependencyException(
                    message: "Route dependency error occurred, contact support.",
                    innerException: timeoutRouteException);

            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteDependencyException actualRouteDependencyException =
                await Assert.ThrowsAsync<RouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteDependencyException.Should().BeEquivalentTo(
                expectedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteDependencyException))),
                        Times.Once);

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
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
                this.routeService.RetrieveRoutesAsync(someRouteRequest, cancelledToken);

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

            var failedRouteServiceException =
                new FailedRouteServiceException(
                    message: "Failed route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteServiceException =
                new RouteServiceException(
                    message: "Route service error occurred, contact support.",
                    innerException: failedRouteServiceException);

            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteServiceException actualRouteServiceException =
                await Assert.ThrowsAsync<RouteServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteServiceException.Should().BeEquivalentTo(
                expectedRouteServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteServiceException))),
                        Times.Once);

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
