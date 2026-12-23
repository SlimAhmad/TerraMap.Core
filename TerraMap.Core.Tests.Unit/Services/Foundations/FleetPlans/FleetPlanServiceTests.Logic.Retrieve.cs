// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.FleetPlans;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.FleetPlans
{
    public partial class FleetPlanServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFleetPlanAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = CreateRandomFleetPlanRequest();
            FleetPlan randomFleetPlan = CreateRandomFleetPlan();
            FleetPlan retrievedFleetPlan = randomFleetPlan;
            FleetPlan expectedFleetPlan = retrievedFleetPlan.DeepClone();
            SetupCapabilities(CreateFleetPlanCapabilities());

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(inputFleetPlanRequest, cancellationToken))
                    .ReturnsAsync(retrievedFleetPlan);

            // when
            FleetPlan actualFleetPlan =
                await this.fleetPlanService.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(expectedFleetPlan);
            VerifyCapabilitiesCall();

            this.fleetPlanBrokerMock.Verify(broker =>
                broker.GetFleetPlanAsync(inputFleetPlanRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
