// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.FleetPlans.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfFleetPlanRequestIsNullAndLogItAsync()
        {
            // given
            FleetPlanRequest nullFleetPlanRequest = null;

            var nullFleetPlanRequestException =
                new NullFleetPlanRequestException(
                    message: "Fleet plan request is null.");

            var expectedFleetPlanValidationException =
                new FleetPlanValidationException(
                    message: "Fleet plan validation error occurred, fix the errors and try again.",
                    innerException: nullFleetPlanRequestException);

            // when
            ValueTask<FleetPlan> retrieveFleetPlanTask =
                this.fleetPlanService.RetrieveFleetPlanAsync(
                    nullFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            FleetPlanValidationException actualFleetPlanValidationException =
                await Assert.ThrowsAsync<FleetPlanValidationException>(
                    retrieveFleetPlanTask.AsTask);

            // then
            actualFleetPlanValidationException.Should().BeEquivalentTo(
                expectedFleetPlanValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFleetPlanValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
