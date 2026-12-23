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
using TerraMap.Core.Models.Services.Orchestrations.FleetPlans.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.FleetPlans
{
    public partial class FleetPlanOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveFleetPlanIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var expectedFleetPlanOrchestrationDependencyValidationException =
                new FleetPlanOrchestrationDependencyValidationException(
                    message: "Fleet plan orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanOrchestrationDependencyValidationException
                actualFleetPlanOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<FleetPlanOrchestrationDependencyValidationException>(
                        retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedFleetPlanOrchestrationDependencyValidationException);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveFleetPlanIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var expectedFleetPlanOrchestrationDependencyException =
                new FleetPlanOrchestrationDependencyException(
                    message: "Fleet plan orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanOrchestrationDependencyException actualFleetPlanOrchestrationDependencyException =
                await Assert.ThrowsAsync<FleetPlanOrchestrationDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedFleetPlanOrchestrationDependencyException);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveFleetPlanIfTimeoutOccursAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutFleetPlanOrchestrationException =
                new TimeoutFleetPlanOrchestrationException(
                    message: "Failed fleet plan orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedFleetPlanOrchestrationDependencyException =
                new FleetPlanOrchestrationDependencyException(
                    message: "Fleet plan orchestration dependency error occurred, contact support.",
                    innerException: timeoutFleetPlanOrchestrationException);

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanOrchestrationDependencyException actualFleetPlanOrchestrationDependencyException =
                await Assert.ThrowsAsync<FleetPlanOrchestrationDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedFleetPlanOrchestrationDependencyException);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveFleetPlanAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveFleetPlanTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveFleetPlanIfServiceErrorOccursAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();
            var serviceException = new Exception(GetRandomString());

            var failedFleetPlanOrchestrationServiceException =
                new FailedFleetPlanOrchestrationServiceException(
                    message: "Failed fleet plan orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedFleetPlanOrchestrationServiceException =
                new FleetPlanOrchestrationServiceException(
                    message: "Fleet plan orchestration service error occurred, contact support.",
                    innerException: failedFleetPlanOrchestrationServiceException);

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanOrchestrationServiceException actualFleetPlanOrchestrationServiceException =
                await Assert.ThrowsAsync<FleetPlanOrchestrationServiceException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanOrchestrationServiceException.Should().BeEquivalentTo(
                expectedFleetPlanOrchestrationServiceException);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
