// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRoutes
{
    public partial class ValhallaRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var valhallaRouteResponse = new ValhallaRouteResponse
            {
                Code = "DistanceExceeded",
                Message = GetRandomString()
            };

            var rejectedValhallaRouteException =
                new RejectedValhallaRouteException(
                    message: "Valhalla route request was rejected by the server: " +
                        $"DistanceExceeded {valhallaRouteResponse.Message}");

            var expectedValhallaRouteDependencyValidationException =
                new ValhallaRouteDependencyValidationException(
                    message: "Valhalla route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedValhallaRouteException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(valhallaRouteResponse);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteDependencyValidationException actualValhallaRouteDependencyValidationException =
                await Assert.ThrowsAsync<ValhallaRouteDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedValhallaRouteDependencyValidationException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteDependencyValidationException))),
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

            var failedValhallaRouteDependencyException =
                new FailedValhallaRouteDependencyException(
                    message: "Failed Valhalla route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaRouteDependencyException =
                new ValhallaRouteDependencyException(
                    message: "Valhalla route dependency error occurred, contact support.",
                    innerException: failedValhallaRouteDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteDependencyException actualValhallaRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteDependencyException))),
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

            var failedValhallaRouteDependencyException =
                new FailedValhallaRouteDependencyException(
                    message: "Failed Valhalla route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaRouteDependencyException =
                new ValhallaRouteDependencyException(
                    message: "Valhalla route dependency error occurred, contact support.",
                    innerException: failedValhallaRouteDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteDependencyException actualValhallaRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteDependencyException))),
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

            var timeoutValhallaRouteException =
                new TimeoutValhallaRouteException(
                    message: "Failed Valhalla route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedValhallaRouteDependencyException =
                new ValhallaRouteDependencyException(
                    message: "Valhalla route dependency error occurred, contact support.",
                    innerException: timeoutValhallaRouteException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteDependencyException actualValhallaRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaRouteDependencyException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteDependencyException))),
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
                this.valhallaRouteService.RetrieveRoutesAsync(someRouteRequest, cancelledToken);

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

            var failedValhallaRouteServiceException =
                new FailedValhallaRouteServiceException(
                    message: "Failed Valhalla route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedValhallaRouteServiceException =
                new ValhallaRouteServiceException(
                    message: "Valhalla route service error occurred, contact support.",
                    innerException: failedValhallaRouteServiceException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.valhallaRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteServiceException actualValhallaRouteServiceException =
                await Assert.ThrowsAsync<ValhallaRouteServiceException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualValhallaRouteServiceException.Should().BeEquivalentTo(
                expectedValhallaRouteServiceException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostRouteRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
