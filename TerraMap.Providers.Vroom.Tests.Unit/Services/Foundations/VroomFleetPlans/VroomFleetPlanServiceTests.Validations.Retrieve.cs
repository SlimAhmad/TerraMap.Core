// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
    }
}
