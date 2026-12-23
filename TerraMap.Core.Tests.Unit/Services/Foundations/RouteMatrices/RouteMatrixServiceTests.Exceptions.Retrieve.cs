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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRandomRouteMatrixRequest();
            var providerException = new FakeRouteMatrixProviderValidationException(GetRandomString());

            var rejectedRouteMatrixException =
                new RejectedRouteMatrixException(
                    message: "Route matrix request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedRouteMatrixDependencyValidationException =
                new RouteMatrixDependencyValidationException(
                    message: "Route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedRouteMatrixException);

            SetupCapabilities(CreateRouteMatrixCapabilities());

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixDependencyValidationException actualRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<RouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteMatrixDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixDependencyValidationException))),
                        Times.Once);

            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRandomRouteMatrixRequest();

            var failedRouteMatrixDependencyException =
                new FailedRouteMatrixDependencyException(
                    message: "Failed route matrix dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedRouteMatrixDependencyException =
                new RouteMatrixDependencyException(
                    message: "Route matrix dependency error occurred, contact support.",
                    innerException: failedRouteMatrixDependencyException);

            SetupCapabilities(CreateRouteMatrixCapabilities());

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixDependencyException actualRouteMatrixDependencyException =
                await Assert.ThrowsAsync<RouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedRouteMatrixDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixDependencyException))),
                        Times.Once);

            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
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
            RouteMatrixRequest someRouteMatrixRequest = CreateRandomRouteMatrixRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutRouteMatrixException =
                new TimeoutRouteMatrixException(
                    message: "Failed route matrix timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteMatrixDependencyException =
                new RouteMatrixDependencyException(
                    message: "Route matrix dependency error occurred, contact support.",
                    innerException: timeoutRouteMatrixException);

            SetupCapabilities(CreateRouteMatrixCapabilities());

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixDependencyException actualRouteMatrixDependencyException =
                await Assert.ThrowsAsync<RouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedRouteMatrixDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixDependencyException))),
                        Times.Once);

            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRandomRouteMatrixRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRouteMatrixTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRandomRouteMatrixRequest();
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

            SetupCapabilities(CreateRouteMatrixCapabilities());

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixServiceException actualRouteMatrixServiceException =
                await Assert.ThrowsAsync<RouteMatrixServiceException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixServiceException.Should().BeEquivalentTo(
                expectedRouteMatrixServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixServiceException))),
                        Times.Once);

            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixAsync(someRouteMatrixRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
