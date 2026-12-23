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
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;

namespace TerraMap.Providers.Vroom.Tests.Unit.Services.Foundations.VroomFleetPlans
{
    public partial class VroomFleetPlanServiceTests
    {
        [Theory]
        [InlineData(2)]
        [InlineData(4)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync(int code)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var vroomPlanResponse = new VroomPlanResponse { Code = code, Error = GetRandomString() };

            var rejectedVroomFleetPlanException =
                new RejectedVroomFleetPlanException(
                    message: $"VROOM fleet plan request was rejected by the server: {vroomPlanResponse.Error}");

            var expectedVroomFleetPlanDependencyValidationException =
                new VroomFleetPlanDependencyValidationException(
                    message: "VROOM fleet plan dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedVroomFleetPlanException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(vroomPlanResponse);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanDependencyValidationException actualVroomFleetPlanDependencyValidationException =
                await Assert.ThrowsAsync<VroomFleetPlanDependencyValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanDependencyValidationException.Should().BeEquivalentTo(
                expectedVroomFleetPlanDependencyValidationException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var failedVroomFleetPlanDependencyException =
                new FailedVroomFleetPlanDependencyException(
                    message: "Failed VROOM fleet plan dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedVroomFleetPlanDependencyException =
                new VroomFleetPlanDependencyException(
                    message: "VROOM fleet plan dependency error occurred, contact support.",
                    innerException: failedVroomFleetPlanDependencyException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanDependencyException actualVroomFleetPlanDependencyException =
                await Assert.ThrowsAsync<VroomFleetPlanDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanDependencyException.Should().BeEquivalentTo(
                expectedVroomFleetPlanDependencyException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var failedVroomFleetPlanDependencyException =
                new FailedVroomFleetPlanDependencyException(
                    message: "Failed VROOM fleet plan dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedVroomFleetPlanDependencyException =
                new VroomFleetPlanDependencyException(
                    message: "VROOM fleet plan dependency error occurred, contact support.",
                    innerException: failedVroomFleetPlanDependencyException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanDependencyException actualVroomFleetPlanDependencyException =
                await Assert.ThrowsAsync<VroomFleetPlanDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanDependencyException.Should().BeEquivalentTo(
                expectedVroomFleetPlanDependencyException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();

            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: true));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutVroomFleetPlanException =
                new TimeoutVroomFleetPlanException(
                    message: "Failed VROOM fleet plan timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedVroomFleetPlanDependencyException =
                new VroomFleetPlanDependencyException(
                    message: "VROOM fleet plan dependency error occurred, contact support.",
                    innerException: timeoutVroomFleetPlanException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanDependencyException actualVroomFleetPlanDependencyException =
                await Assert.ThrowsAsync<VroomFleetPlanDependencyException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanDependencyException.Should().BeEquivalentTo(
                expectedVroomFleetPlanDependencyException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveFleetPlanTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            FleetPlanRequest someFleetPlanRequest = CreateFleetPlanRequest();
            var serviceException = new Exception(GetRandomString());

            var failedVroomFleetPlanServiceException =
                new FailedVroomFleetPlanServiceException(
                    message: "Failed VROOM fleet plan service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedVroomFleetPlanServiceException =
                new VroomFleetPlanServiceException(
                    message: "VROOM fleet plan service error occurred, contact support.",
                    innerException: failedVroomFleetPlanServiceException);

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    someFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanServiceException actualVroomFleetPlanServiceException =
                await Assert.ThrowsAsync<VroomFleetPlanServiceException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanServiceException.Should().BeEquivalentTo(
                expectedVroomFleetPlanServiceException);

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.IsAny<VroomPlanRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
