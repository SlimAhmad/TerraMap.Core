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
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRoutes
{
    public partial class OsrmRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var osrmRouteResponse = new OsrmRouteResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmRouteException =
                new RejectedOsrmRouteException(
                    message: "OSRM route request was rejected by the server: " +
                        $"TooBig {osrmRouteResponse.Message}");

            var expectedOsrmRouteDependencyValidationException =
                new OsrmRouteDependencyValidationException(
                    message: "OSRM route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOsrmRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmRouteResponse);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteDependencyValidationException actualOsrmRouteDependencyValidationException =
                await Assert.ThrowsAsync<OsrmRouteDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var failedOsrmRouteDependencyException =
                new FailedOsrmRouteDependencyException(
                    message: "Failed OSRM route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmRouteDependencyException =
                new OsrmRouteDependencyException(
                    message: "OSRM route dependency error occurred, contact support.",
                    innerException: failedOsrmRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteDependencyException actualOsrmRouteDependencyException =
                await Assert.ThrowsAsync<OsrmRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var failedOsrmRouteDependencyException =
                new FailedOsrmRouteDependencyException(
                    message: "Failed OSRM route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmRouteDependencyException =
                new OsrmRouteDependencyException(
                    message: "OSRM route dependency error occurred, contact support.",
                    innerException: failedOsrmRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteDependencyException actualOsrmRouteDependencyException =
                await Assert.ThrowsAsync<OsrmRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOsrmRouteException =
                new TimeoutOsrmRouteException(
                    message: "Failed OSRM route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOsrmRouteDependencyException =
                new OsrmRouteDependencyException(
                    message: "OSRM route dependency error occurred, contact support.",
                    innerException: timeoutOsrmRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteDependencyException actualOsrmRouteDependencyException =
                await Assert.ThrowsAsync<OsrmRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(someRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRoutesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedOsrmRouteServiceException =
                new FailedOsrmRouteServiceException(
                    message: "Failed OSRM route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOsrmRouteServiceException =
                new OsrmRouteServiceException(
                    message: "OSRM route service error occurred, contact support.",
                    innerException: failedOsrmRouteServiceException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.osrmRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteServiceException actualOsrmRouteServiceException =
                await Assert.ThrowsAsync<OsrmRouteServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualOsrmRouteServiceException.Should().BeEquivalentTo(
                expectedOsrmRouteServiceException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
