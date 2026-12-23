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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmMatchedRoutes
{
    public partial class OsrmMatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var osrmMatchResponse = new OsrmMatchResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmMatchedRouteException =
                new RejectedOsrmMatchedRouteException(
                    message: "OSRM matched route request was rejected by the server: " +
                        $"TooBig {osrmMatchResponse.Message}");

            var expectedOsrmMatchedRouteDependencyValidationException =
                new OsrmMatchedRouteDependencyValidationException(
                    message: "OSRM matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOsrmMatchedRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmMatchResponse);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteDependencyValidationException actualOsrmMatchedRouteDependencyValidationException =
                await Assert.ThrowsAsync<OsrmMatchedRouteDependencyValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var failedOsrmMatchedRouteDependencyException =
                new FailedOsrmMatchedRouteDependencyException(
                    message: "Failed OSRM matched route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmMatchedRouteDependencyException =
                new OsrmMatchedRouteDependencyException(
                    message: "OSRM matched route dependency error occurred, contact support.",
                    innerException: failedOsrmMatchedRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteDependencyException actualOsrmMatchedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var failedOsrmMatchedRouteDependencyException =
                new FailedOsrmMatchedRouteDependencyException(
                    message: "Failed OSRM matched route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmMatchedRouteDependencyException =
                new OsrmMatchedRouteDependencyException(
                    message: "OSRM matched route dependency error occurred, contact support.",
                    innerException: failedOsrmMatchedRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteDependencyException actualOsrmMatchedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOsrmMatchedRouteException =
                new TimeoutOsrmMatchedRouteException(
                    message: "Failed OSRM matched route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOsrmMatchedRouteDependencyException =
                new OsrmMatchedRouteDependencyException(
                    message: "OSRM matched route dependency error occurred, contact support.",
                    innerException: timeoutOsrmMatchedRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteDependencyException actualOsrmMatchedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmMatchedRouteDependencyException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(someMatchedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveMatchedRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedOsrmMatchedRouteServiceException =
                new FailedOsrmMatchedRouteServiceException(
                    message: "Failed OSRM matched route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOsrmMatchedRouteServiceException =
                new OsrmMatchedRouteServiceException(
                    message: "OSRM matched route service error occurred, contact support.",
                    innerException: failedOsrmMatchedRouteServiceException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteServiceException actualOsrmMatchedRouteServiceException =
                await Assert.ThrowsAsync<OsrmMatchedRouteServiceException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteServiceException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteServiceException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
