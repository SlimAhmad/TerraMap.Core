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
using TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions;

namespace TerraMap.Providers.Vroom.Tests.Unit.Services.Foundations.VroomFleetPlans
{
    public partial class VroomFleetPlanServiceTests
    {
        public static TheoryData<Action<FleetPlanRequest>, string, string> InvalidRequests()
        {
            const string message = "At least 1 is required";
            const string vehicles = nameof(FleetPlanRequest.Vehicles);
            const string jobs = nameof(FleetPlanRequest.Jobs);

            return new TheoryData<Action<FleetPlanRequest>, string, string>
            {
                { request => request.Vehicles = null, vehicles, message },
                { request => request.Vehicles = [], vehicles, message },
                { request => request.Vehicles = [null], vehicles, message },
                { request => request.Jobs = null, jobs, message },
                { request => request.Jobs = [], jobs, message },
                { request => request.Jobs = [null], jobs, message }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            FleetPlanRequest nullFleetPlanRequest = null;

            var nullVroomFleetPlanRequestException =
                new NullVroomFleetPlanRequestException(
                    message: "VROOM fleet plan request is null.");

            var expectedVroomFleetPlanValidationException =
                new VroomFleetPlanValidationException(
                    message: "VROOM fleet plan validation error occurred, fix the errors and try again.",
                    innerException: nullVroomFleetPlanRequestException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    nullFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanValidationException actualVroomFleetPlanValidationException =
                await Assert.ThrowsAsync<VroomFleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanValidationException.Should().BeEquivalentTo(
                expectedVroomFleetPlanValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            Action<FleetPlanRequest> invalidateFleetPlanRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            FleetPlanRequest invalidFleetPlanRequest = CreateFleetPlanRequest();
            invalidateFleetPlanRequest(invalidFleetPlanRequest);

            var invalidVroomFleetPlanRequestException =
                new InvalidVroomFleetPlanRequestException(
                    message: "VROOM fleet plan request is invalid, fix the errors and try again.");

            invalidVroomFleetPlanRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedVroomFleetPlanValidationException =
                new VroomFleetPlanValidationException(
                    message: "VROOM fleet plan validation error occurred, fix the errors and try again.",
                    innerException: invalidVroomFleetPlanRequestException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    invalidFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            VroomFleetPlanValidationException actualVroomFleetPlanValidationException =
                await Assert.ThrowsAsync<VroomFleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualVroomFleetPlanValidationException.Should().BeEquivalentTo(
                expectedVroomFleetPlanValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVroomFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
