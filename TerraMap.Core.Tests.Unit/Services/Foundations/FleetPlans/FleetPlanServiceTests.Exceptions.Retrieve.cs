// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();
            var providerException = new FakeFleetPlanProviderValidationException(GetRandomString());

            var rejectedFleetPlanException =
                new RejectedFleetPlanException(
                    message: "Fleet plan request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedFleetPlanDependencyValidationException =
                new FleetPlanDependencyValidationException(
                    message: "Fleet plan dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedFleetPlanException);

            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanDependencyValidationException actualFleetPlanDependencyValidationException =
                await Assert.ThrowsAsync<FleetPlanDependencyValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanDependencyValidationException.Should().BeEquivalentTo(
                expectedFleetPlanDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanDependencyValidationException))),
                        Times.Once);

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();

            var failedFleetPlanDependencyException =
                new FailedFleetPlanDependencyException(
                    message: "Failed fleet plan dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedFleetPlanDependencyException =
                new FleetPlanDependencyException(
                    message: "Fleet plan dependency error occurred, contact support.",
                    innerException: failedFleetPlanDependencyException);

            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanDependencyException actualFleetPlanDependencyException =
                await Assert.ThrowsAsync<FleetPlanDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanDependencyException.Should().BeEquivalentTo(
                expectedFleetPlanDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanDependencyException))),
                        Times.Once);

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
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
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutFleetPlanException =
                new TimeoutFleetPlanException(
                    message: "Failed fleet plan timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedFleetPlanDependencyException =
                new FleetPlanDependencyException(
                    message: "Fleet plan dependency error occurred, contact support.",
                    innerException: timeoutFleetPlanException);

            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanDependencyException actualFleetPlanDependencyException =
                await Assert.ThrowsAsync<FleetPlanDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanDependencyException.Should().BeEquivalentTo(
                expectedFleetPlanDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanDependencyException))),
                        Times.Once);

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(someFleetPlanRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveFleetPlanTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateRandomFleetPlanRequest();
            var serviceException = new Exception(GetRandomString());

            var failedFleetPlanServiceException =
                new FailedFleetPlanServiceException(
                    message: "Failed fleet plan service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedFleetPlanServiceException =
                new FleetPlanServiceException(
                    message: "Fleet plan service error occurred, contact support.",
                    innerException: failedFleetPlanServiceException);

            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanServiceException actualFleetPlanServiceException =
                await Assert.ThrowsAsync<FleetPlanServiceException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanServiceException.Should().BeEquivalentTo(
                expectedFleetPlanServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanServiceException))),
                        Times.Once);

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
