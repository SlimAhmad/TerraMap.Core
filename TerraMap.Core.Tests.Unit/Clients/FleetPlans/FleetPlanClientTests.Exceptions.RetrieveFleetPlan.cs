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
using TerraMap.Core.Models.Clients.FleetPlans.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.FleetPlans
{
    public partial class FleetPlanClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedFleetPlanClientValidationException =
                new FleetPlanClientValidationException(
                    message: "Fleet plan client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.fleetPlanOrchestrationServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanClient.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanClientValidationException actualFleetPlanClientValidationException =
                await Assert.ThrowsAsync<FleetPlanClientValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanClientValidationException.Should().BeEquivalentTo(
                expectedFleetPlanClientValidationException);

            this.fleetPlanOrchestrationServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.fleetPlanOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedFleetPlanClientDependencyException =
                new FleetPlanClientDependencyException(
                    message: "Fleet plan client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.fleetPlanOrchestrationServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanClient.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanClientDependencyException actualFleetPlanClientDependencyException =
                await Assert.ThrowsAsync<FleetPlanClientDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanClientDependencyException.Should().BeEquivalentTo(
                expectedFleetPlanClientDependencyException);

            this.fleetPlanOrchestrationServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.fleetPlanOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedFleetPlanClientServiceException =
                new FleetPlanClientServiceException(
                    message: "Fleet plan client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.fleetPlanOrchestrationServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanClient.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanClientServiceException actualFleetPlanClientServiceException =
                await Assert.ThrowsAsync<FleetPlanClientServiceException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanClientServiceException.Should().BeEquivalentTo(
                expectedFleetPlanClientServiceException);

            this.fleetPlanOrchestrationServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.fleetPlanOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.fleetPlanOrchestrationServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(someFleetPlanRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanClient.RetrieveFleetPlanAsync(someFleetPlanRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
