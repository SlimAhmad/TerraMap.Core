// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.FleetPlans
{
    public partial class FleetPlanOrchestrationServiceTests
    {
        public static TheoryData<FleetPlanRequest> FleetPlanRequestsWithoutLimits()
        {
            return new TheoryData<FleetPlanRequest>
            {
                null,
                new FleetPlanRequest(),
                new FleetPlanRequest { Vehicles = [null] },
                new FleetPlanRequest { Vehicles = [new FleetVehicle { RouteVehicle = new RouteVehicle() }] },
                CreateFleetPlanRequest()
            };
        }

        [Theory]
        [MemberData(nameof(FleetPlanRequestsWithoutLimits))]
        public async Task ShouldRetrieveFleetPlanWithoutRouteMatricesIfNoneAreNeededAsync(
            FleetPlanRequest inputFleetPlanRequest)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var retrievedFleetPlan = new FleetPlan { Routes = [CreateFleetRoute("van", 0, 1)] };
            FleetPlan expectedFleetPlan = retrievedFleetPlan.DeepClone();

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken))
                    .ReturnsAsync(retrievedFleetPlan);

            // when
            FleetPlan actualFleetPlan =
                await this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    inputFleetPlanRequest,
                    cancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(expectedFleetPlan);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(inputFleetPlanRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveFleetPlanWithVehicleLimitsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = CreateFleetPlanRequest();
            FleetVehicle van = inputFleetPlanRequest.Vehicles[0];
            FleetVehicle truck = CreateTruck(id: "truck", heightInMeters: 3.8);
            FleetVehicle sameTruck = CreateTruck(id: "same truck", heightInMeters: 3.8);
            FleetVehicle highTruck = CreateTruck(id: "high truck", heightInMeters: 4);
            inputFleetPlanRequest.Vehicles.AddRange([truck, sameTruck, highTruck]);
            FleetPlanRequest unchangedFleetPlanRequest = inputFleetPlanRequest.DeepClone();
            FleetPlanRequest expectedFleetPlanRequest = inputFleetPlanRequest.DeepClone();

            List<Coordinate> expectedLocations =
            [
                CreateCoordinate(longitude: 0),
                CreateCoordinate(longitude: 1),
                CreateCoordinate(longitude: 2)
            ];

            expectedFleetPlanRequest.Vehicles[0].RouteMatrixIndex = 0;
            expectedFleetPlanRequest.Vehicles[1].RouteMatrixIndex = 1;
            expectedFleetPlanRequest.Vehicles[2].RouteMatrixIndex = 1;
            expectedFleetPlanRequest.Vehicles[3].RouteMatrixIndex = 2;
            expectedFleetPlanRequest.Locations = expectedLocations;
            RouteMatrix expectedRouteMatrix = CreateRouteMatrix(expectedLocations, expectedLocations);

            expectedFleetPlanRequest.RouteMatrices =
                [expectedRouteMatrix, expectedRouteMatrix, expectedRouteMatrix];

            var retrievedFleetPlan = new FleetPlan
            {
                Routes =
                [
                    CreateFleetRoute("van", 0, 0),
                    CreateFleetRoute("truck", 0, null, 1, 1, 2)
                ],

                UnassignedJobIds = []
            };

            FleetPlan expectedFleetPlan = retrievedFleetPlan.DeepClone();
            expectedFleetPlan.Routes[1].Path = CreatePath(0, 1, 2);
            expectedFleetPlan.Routes[1].DistanceInMeters = 100;
            SetupCapabilities(maximumCoordinateCount: 100, maximumWaypointCount: 20);
            SetupRouteMatrices();
            SetupRoutes();

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(
                    It.Is(SameAs(expectedFleetPlanRequest)),
                    cancellationToken))
                        .ReturnsAsync(retrievedFleetPlan);

            // when
            FleetPlan actualFleetPlan =
                await this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    inputFleetPlanRequest,
                    cancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(expectedFleetPlan);
            inputFleetPlanRequest.Should().BeEquivalentTo(unchangedFleetPlanRequest);

            foreach (FleetVehicle fleetVehicle in new[] { van, truck, highTruck })
            {
                var expectedRouteMatrixRequest = new RouteMatrixRequest
                {
                    Origins = expectedLocations,
                    Destinations = expectedLocations,
                    Profile = fleetVehicle.Profile,
                    Vehicle = fleetVehicle.RouteVehicle
                };

                this.routeMatrixServiceMock.Verify(service =>
                    service.RetrieveRouteMatrixAsync(
                        It.Is(SameAs(expectedRouteMatrixRequest)),
                        cancellationToken),
                            Times.Once);
            }

            VerifyRouteRequest(new RouteRequest
            {
                Waypoints = expectedLocations,
                Profile = RouteProfile.Trucking,
                Vehicle = truck.RouteVehicle
            });

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRouteCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.fleetPlanServiceMock.Verify(service =>
                service.RetrieveFleetPlanAsync(
                    It.Is(SameAs(expectedFleetPlanRequest)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSplitRequestsThatAreTooBigForProvidersAsync()
        {
            // given
            FleetPlanRequest inputFleetPlanRequest = CreateFleetPlanRequest();
            inputFleetPlanRequest.Vehicles = [CreateTruck(id: "truck", heightInMeters: 3.8)];

            List<Coordinate> locations =
            [
                CreateCoordinate(longitude: 0),
                CreateCoordinate(longitude: 1),
                CreateCoordinate(longitude: 2)
            ];

            FleetPlanRequest actualFleetPlanRequest = null;
            SetupCapabilities(maximumCoordinateCount: 5, maximumWaypointCount: 3);
            SetupRouteMatrices();
            SetupRoutes();

            this.fleetPlanServiceMock.Setup(service =>
                service.RetrieveFleetPlanAsync(It.IsAny<FleetPlanRequest>(), It.IsAny<CancellationToken>()))
                    .Callback((FleetPlanRequest fleetPlanRequest, CancellationToken _) =>
                        actualFleetPlanRequest = fleetPlanRequest)
                    .ReturnsAsync(new FleetPlan { Routes = [CreateFleetRoute("truck", 0, 1, 2, 3, 4, 5)] });

            // when
            FleetPlan actualFleetPlan =
                await this.fleetPlanOrchestrationService.RetrieveFleetPlanAsync(
                    inputFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualFleetPlanRequest.RouteMatrices.Single().Cells.Should().BeEquivalentTo(
                CreateRouteMatrix(locations, locations).Cells);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(
                    It.Is<RouteMatrixRequest>(request =>
                        request.Origins.Count <= 2 && request.Destinations.Count <= 2),
                    It.IsAny<CancellationToken>()),
                        Times.Exactly(4));

            FleetRoute actualFleetRoute = actualFleetPlan.Routes.Single();
            actualFleetRoute.Path.Should().BeEquivalentTo(CreatePath(0, 1, 2, 3, 4, 5));
            actualFleetRoute.DistanceInMeters.Should().Be(300);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(
                    It.Is<RouteRequest>(request => request.Waypoints.Count <= 3),
                    It.IsAny<CancellationToken>()),
                        Times.Exactly(3));
        }
    }
}
