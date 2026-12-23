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
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;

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

        [Fact]
        public async Task ShouldRetrieveFleetPlanWithBreaksAndRouteMatricesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = CreateRandomFleetPlanRequest();
            FleetVehicle fleetVehicle = inputFleetPlanRequest.Vehicles[0];
            TimeWindow workingHours = fleetVehicle.WorkingHours;
            inputFleetPlanRequest.RouteMatrices = [new RouteMatrix()];
            fleetVehicle.RouteMatrixIndex = 0;

            // With a matrix, the provider doesn't need to know the way to travel.
            fleetVehicle.Profile = RouteProfile.Trucking;

            var earlyTimeWindow = new TimeWindow
            {
                Start = workingHours.Start.AddDays(-1),
                End = workingHours.Start.AddMinutes(30)
            };

            fleetVehicle.Breaks =
            [
                CreateFleetBreak(hours: 0.5),
                CreateFleetBreak(hours: 0.5, workingHours),
                CreateFleetBreak(hours: 0.5, earlyTimeWindow)
            ];

            FleetPlan retrievedFleetPlan = CreateRandomFleetPlan();
            FleetPlan expectedFleetPlan = retrievedFleetPlan.DeepClone();
            FleetPlanCapabilities fleetPlanCapabilities = CreateFleetPlanCapabilities();
            fleetPlanCapabilities.IsBreaksSupported = true;
            fleetPlanCapabilities.IsRouteMatricesSupported = true;
            SetupCapabilities(fleetPlanCapabilities);

            this.fleetPlanBrokerMock.Setup(broker =>
                broker.GetFleetPlanAsync(inputFleetPlanRequest, cancellationToken))
                    .ReturnsAsync(retrievedFleetPlan);

            // when
            FleetPlan actualFleetPlan =
                await this.fleetPlanService.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(expectedFleetPlan);
        }
    }
}
