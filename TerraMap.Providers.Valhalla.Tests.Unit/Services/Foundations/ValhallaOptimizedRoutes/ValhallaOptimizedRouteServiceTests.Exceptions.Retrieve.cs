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
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaOptimizedRoutes
{
    public partial class ValhallaOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var valhallaTripResponse = new ValhallaTripResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedValhallaOptimizedRouteException =
                new RejectedValhallaOptimizedRouteException(
                    message: "Valhalla optimized route request was rejected by the server: " +
                        $"TooBig {valhallaTripResponse.Message}");

            var expectedValhallaOptimizedRouteDependencyValidationException =
                new ValhallaOptimizedRouteDependencyValidationException(
                    message: "Valhalla optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedValhallaOptimizedRouteException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(valhallaTripResponse);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteDependencyValidationException
                actualValhallaOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteDependencyValidationException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteDependencyValidationException))),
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

            var failedValhallaOptimizedRouteDependencyException =
                new FailedValhallaOptimizedRouteDependencyException(
                    message: "Failed Valhalla optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaOptimizedRouteDependencyException =
                new ValhallaOptimizedRouteDependencyException(
                    message: "Valhalla optimized route dependency error occurred, contact support.",
                    innerException: failedValhallaOptimizedRouteDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteDependencyException actualValhallaOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteDependencyException))),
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

            var failedValhallaOptimizedRouteDependencyException =
                new FailedValhallaOptimizedRouteDependencyException(
                    message: "Failed Valhalla optimized route dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedValhallaOptimizedRouteDependencyException =
                new ValhallaOptimizedRouteDependencyException(
                    message: "Valhalla optimized route dependency error occurred, contact support.",
                    innerException: failedValhallaOptimizedRouteDependencyException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteDependencyException actualValhallaOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteDependencyException))),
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

            var timeoutValhallaOptimizedRouteException =
                new TimeoutValhallaOptimizedRouteException(
                    message: "Failed Valhalla optimized route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedValhallaOptimizedRouteDependencyException =
                new ValhallaOptimizedRouteDependencyException(
                    message: "Valhalla optimized route dependency error occurred, contact support.",
                    innerException: timeoutValhallaOptimizedRouteException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteDependencyException actualValhallaOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteDependencyException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteDependencyException))),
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
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    cancelledToken);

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

            var failedValhallaOptimizedRouteServiceException =
                new FailedValhallaOptimizedRouteServiceException(
                    message: "Failed Valhalla optimized route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedValhallaOptimizedRouteServiceException =
                new ValhallaOptimizedRouteServiceException(
                    message: "Valhalla optimized route service error occurred, contact support.",
                    innerException: failedValhallaOptimizedRouteServiceException);

            this.valhallaBrokerMock.Setup(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteServiceException actualValhallaOptimizedRouteServiceException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteServiceException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteServiceException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteServiceException);

            this.valhallaBrokerMock.Verify(broker =>
                broker.PostTripRequestAsync(
                    It.IsAny<ValhallaRouteRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
