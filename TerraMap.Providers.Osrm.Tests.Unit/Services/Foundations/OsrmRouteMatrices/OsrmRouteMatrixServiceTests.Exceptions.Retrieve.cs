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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRouteMatrices
{
    public partial class OsrmRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var osrmTableResponse = new OsrmTableResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmRouteMatrixException =
                new RejectedOsrmRouteMatrixException(
                    message: "OSRM route matrix request was rejected by the server: " +
                        $"TooBig {osrmTableResponse.Message}");

            var expectedOsrmRouteMatrixDependencyValidationException =
                new OsrmRouteMatrixDependencyValidationException(
                    message: "OSRM route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOsrmRouteMatrixException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmTableResponse);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixDependencyValidationException actualOsrmRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<OsrmRouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedOsrmRouteMatrixDependencyException =
                new FailedOsrmRouteMatrixDependencyException(
                    message: "Failed OSRM route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmRouteMatrixDependencyException =
                new OsrmRouteMatrixDependencyException(
                    message: "OSRM route matrix dependency error occurred, contact support.",
                    innerException: failedOsrmRouteMatrixDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixDependencyException actualOsrmRouteMatrixDependencyException =
                await Assert.ThrowsAsync<OsrmRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var failedOsrmRouteMatrixDependencyException =
                new FailedOsrmRouteMatrixDependencyException(
                    message: "Failed OSRM route matrix dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedOsrmRouteMatrixDependencyException =
                new OsrmRouteMatrixDependencyException(
                    message: "OSRM route matrix dependency error occurred, contact support.",
                    innerException: failedOsrmRouteMatrixDependencyException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixDependencyException actualOsrmRouteMatrixDependencyException =
                await Assert.ThrowsAsync<OsrmRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOsrmRouteMatrixException =
                new TimeoutOsrmRouteMatrixException(
                    message: "Failed OSRM route matrix timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOsrmRouteMatrixDependencyException =
                new OsrmRouteMatrixDependencyException(
                    message: "OSRM route matrix dependency error occurred, contact support.",
                    innerException: timeoutOsrmRouteMatrixException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixDependencyException actualOsrmRouteMatrixDependencyException =
                await Assert.ThrowsAsync<OsrmRouteMatrixDependencyException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixDependencyException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixDependencyException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(someRouteMatrixRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveRouteMatrixTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();
            var serviceException = new Exception(GetRandomString());

            var failedOsrmRouteMatrixServiceException =
                new FailedOsrmRouteMatrixServiceException(
                    message: "Failed OSRM route matrix service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOsrmRouteMatrixServiceException =
                new OsrmRouteMatrixServiceException(
                    message: "OSRM route matrix service error occurred, contact support.",
                    innerException: failedOsrmRouteMatrixServiceException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixServiceException actualOsrmRouteMatrixServiceException =
                await Assert.ThrowsAsync<OsrmRouteMatrixServiceException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixServiceException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixServiceException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
