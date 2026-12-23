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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            var providerException = new FakeMatchedRouteProviderValidationException(GetRandomString());

            var rejectedMatchedRouteException =
                new RejectedMatchedRouteException(
                    message: "Matched route request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedMatchedRouteDependencyValidationException =
                new MatchedRouteDependencyValidationException(
                    message: "Matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMatchedRouteException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteDependencyValidationException actualMatchedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MatchedRouteDependencyValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteDependencyValidationException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();

            var failedMatchedRouteDependencyException =
                new FailedMatchedRouteDependencyException(
                    message: "Failed matched route dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedMatchedRouteDependencyException =
                new MatchedRouteDependencyException(
                    message: "Matched route dependency error occurred, contact support.",
                    innerException: failedMatchedRouteDependencyException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteDependencyException actualMatchedRouteDependencyException =
                await Assert.ThrowsAsync<MatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedMatchedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteDependencyException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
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
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMatchedRouteException =
                new TimeoutMatchedRouteException(
                    message: "Failed matched route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMatchedRouteDependencyException =
                new MatchedRouteDependencyException(
                    message: "Matched route dependency error occurred, contact support.",
                    innerException: timeoutMatchedRouteException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteDependencyException actualMatchedRouteDependencyException =
                await Assert.ThrowsAsync<MatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedMatchedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteDependencyException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveMatchedRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMatchedRouteServiceException =
                new FailedMatchedRouteServiceException(
                    message: "Failed matched route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMatchedRouteServiceException =
                new MatchedRouteServiceException(
                    message: "Matched route service error occurred, contact support.",
                    innerException: failedMatchedRouteServiceException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteServiceException actualMatchedRouteServiceException =
                await Assert.ThrowsAsync<MatchedRouteServiceException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteServiceException.Should().BeEquivalentTo(
                expectedMatchedRouteServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteServiceException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
