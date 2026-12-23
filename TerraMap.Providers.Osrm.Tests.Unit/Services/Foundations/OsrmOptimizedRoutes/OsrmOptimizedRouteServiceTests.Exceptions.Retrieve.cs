// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmOptimizedRoutes
{
    public partial class OsrmOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var osrmTripResponse = new OsrmTripResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmOptimizedRouteException =
                new RejectedOsrmOptimizedRouteException(
                    message: "OSRM optimized route request was rejected by the server: " +
                        $"TooBig {osrmTripResponse.Message}");

            var expectedOsrmOptimizedRouteDependencyValidationException =
                new OsrmOptimizedRouteDependencyValidationException(
                    message: "OSRM optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedOsrmOptimizedRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmTripResponse);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteDependencyValidationException actualOsrmOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var failedOsrmOptimizedRouteDependencyException =
                new FailedOsrmOptimizedRouteDependencyException(
                    message: "Failed OSRM optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmOptimizedRouteDependencyException =
                new OsrmOptimizedRouteDependencyException(
                    message: "OSRM optimized route dependency error occurred, contact support.",
                    innerException: failedOsrmOptimizedRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteDependencyException actualOsrmOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var failedOsrmOptimizedRouteDependencyException =
                new FailedOsrmOptimizedRouteDependencyException(
                    message: "Failed OSRM optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmOptimizedRouteDependencyException =
                new OsrmOptimizedRouteDependencyException(
                    message: "OSRM optimized route dependency error occurred, contact support.",
                    innerException: failedOsrmOptimizedRouteDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteDependencyException actualOsrmOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOsrmOptimizedRouteException =
                new TimeoutOsrmOptimizedRouteException(
                    message: "Failed OSRM optimized route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOsrmOptimizedRouteDependencyException =
                new OsrmOptimizedRouteDependencyException(
                    message: "OSRM optimized route dependency error occurred, contact support.",
                    innerException: timeoutOsrmOptimizedRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteDependencyException actualOsrmOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveOptimizedRouteTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedOsrmOptimizedRouteServiceException =
                new FailedOsrmOptimizedRouteServiceException(
                    message: "Failed OSRM optimized route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOsrmOptimizedRouteServiceException =
                new OsrmOptimizedRouteServiceException(
                    message: "OSRM optimized route service error occurred, contact support.",
                    innerException: failedOsrmOptimizedRouteServiceException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteServiceException actualOsrmOptimizedRouteServiceException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteServiceException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteServiceException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteServiceException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
