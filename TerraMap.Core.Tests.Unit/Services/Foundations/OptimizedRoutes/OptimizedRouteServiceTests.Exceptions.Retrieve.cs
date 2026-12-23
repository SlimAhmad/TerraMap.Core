// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    public partial class OptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            var providerException = new FakeOptimizedRouteProviderValidationException(GetRandomString());

            var rejectedOptimizedRouteException =
                new RejectedOptimizedRouteException(
                    message: "Optimized route request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedOptimizedRouteDependencyValidationException =
                new OptimizedRouteDependencyValidationException(
                    message: "Optimized route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOptimizedRouteException);

            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteDependencyValidationException actualOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<OptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedOptimizedRouteDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteDependencyValidationException))),
                        Times.Once);

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();

            var failedOptimizedRouteDependencyException =
                new FailedOptimizedRouteDependencyException(
                    message: "Failed optimized route dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedOptimizedRouteDependencyException =
                new OptimizedRouteDependencyException(
                    message: "Optimized route dependency error occurred, contact support.",
                    innerException: failedOptimizedRouteDependencyException);

            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteDependencyException actualOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<OptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedOptimizedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteDependencyException))),
                        Times.Once);

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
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
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOptimizedRouteException =
                new TimeoutOptimizedRouteException(
                    message: "Failed optimized route timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOptimizedRouteDependencyException =
                new OptimizedRouteDependencyException(
                    message: "Optimized route dependency error occurred, contact support.",
                    innerException: timeoutOptimizedRouteException);

            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteDependencyException actualOptimizedRouteDependencyException =
                await Assert.ThrowsAsync<OptimizedRouteDependencyException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteDependencyException.Should().BeEquivalentTo(
                expectedOptimizedRouteDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteDependencyException))),
                        Times.Once);

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(someOptimizedRouteRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveOptimizedRouteTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            var serviceException = new Exception(GetRandomString());

            var failedOptimizedRouteServiceException =
                new FailedOptimizedRouteServiceException(
                    message: "Failed optimized route service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOptimizedRouteServiceException =
                new OptimizedRouteServiceException(
                    message: "Optimized route service error occurred, contact support.",
                    innerException: failedOptimizedRouteServiceException);

            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteServiceException actualOptimizedRouteServiceException =
                await Assert.ThrowsAsync<OptimizedRouteServiceException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteServiceException.Should().BeEquivalentTo(
                expectedOptimizedRouteServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteServiceException))),
                        Times.Once);

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
