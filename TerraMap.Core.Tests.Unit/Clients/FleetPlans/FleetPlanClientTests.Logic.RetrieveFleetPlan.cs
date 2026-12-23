// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.FleetPlans
{
    public partial class FleetPlanClientTests
    {
        [Fact]
        public async Task ShouldRetrieveFleetPlanAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = new Filler<FleetPlanRequest>().WithDates().Create();
            FleetPlan returnedValue = new Filler<FleetPlan>().WithDates().Create();
            FleetPlan expectedValue = returnedValue.DeepClone();

            this.fleetPlanOrchestrationServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            FleetPlan actualValue =
                await this.fleetPlanClient.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.fleetPlanOrchestrationServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken),
                    Times.Once);

            this.fleetPlanOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
