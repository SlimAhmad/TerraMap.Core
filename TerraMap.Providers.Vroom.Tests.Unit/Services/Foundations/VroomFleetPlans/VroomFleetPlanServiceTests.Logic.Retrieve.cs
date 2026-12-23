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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;

namespace TerraMap.Providers.Vroom.Tests.Unit.Services.Foundations.VroomFleetPlans
{
    public partial class VroomFleetPlanServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFleetPlanAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            FleetPlanRequest inputFleetPlanRequest = CreateDetailedFleetPlanRequest();
            VroomPlanRequest expectedVroomPlanRequest = CreateDetailedVroomPlanRequest();

            var vroomRoute = new VroomRoute
            {
                Vehicle = 1,
                Distance = 1200,
                Duration = 180,
                WaitingTime = 30,

                Steps =
                [
                    new VroomStep { Type = "start", Location = [3.4, 6.5], Arrival = 111600 },
                    new VroomStep { Type = "job", Id = 0, Location = [3.5, 6.6], Arrival = 111660, Service = 91 },
                    new VroomStep { Type = "pickup", Id = 2, Location = [3.7, 6.8], Arrival = 111780 },
                    new VroomStep { Type = "delivery", Id = 2, Location = [3.8, 6.9], Arrival = 111790 },
                    new VroomStep { Type = "job", Id = 1, Location = [3.6, 6.7], Arrival = 111800, WaitingTime = 30 },
                    new VroomStep { Type = "end", Location = [3.41, 6.51], Arrival = 111840 }
                ],

                Geometry = "_p~iF~ps|U_ulLnnqC_mqNvxq`@"
            };

            var vroomPlanResponse = new VroomPlanResponse
            {
                Unassigned =
                [
                    new VroomUnassignedJob { Id = 4 },
                    new VroomUnassignedJob { Id = 4 },
                    new VroomUnassignedJob { Id = 3 }
                ],

                Routes = [vroomRoute]
            };

            FleetPlan expectedFleetPlan = CreateDetailedFleetPlan();

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.Is(SameVroomPlanRequestAs(expectedVroomPlanRequest)),
                    cancellationToken))
                        .ReturnsAsync(vroomPlanResponse);

            // when
            FleetPlan actualFleetPlan =
                await this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    inputFleetPlanRequest,
                    cancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(
                expectedFleetPlan,
                options => options.WithStrictOrdering());

            actualFleetPlan.Routes[0].Stops[0].ArrivesAt.Offset.Should().Be(TimeSpan.FromHours(1));

            this.vroomBrokerMock.Verify(broker =>
                broker.PostPlanRequestAsync(
                    It.Is(SameVroomPlanRequestAs(expectedVroomPlanRequest)),
                    cancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveEmptyFleetPlanIfNoJobFitsAsync()
        {
            // given
            FleetPlanRequest inputFleetPlanRequest = CreateFleetPlanRequest();

            var expectedVroomPlanRequest = new VroomPlanRequest
            {
                Vehicles = [new VroomVehicle { End = [3.4, 6.5], TimeWindow = [111600, 140400] }],
                Jobs = [new VroomJob { Location = [3.5, 6.6] }],
                Shipments = [],
                Options = new VroomOptions { G = true }
            };

            var vroomPlanResponse = new VroomPlanResponse
            {
                Unassigned = [new VroomUnassignedJob { Id = 0 }],
                Routes = []
            };

            var expectedFleetPlan = new FleetPlan { Routes = [], UnassignedJobIds = ["parcel"] };

            this.vroomBrokerMock.Setup(broker =>
                broker.PostPlanRequestAsync(
                    It.Is(SameVroomPlanRequestAs(expectedVroomPlanRequest)),
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(vroomPlanResponse);

            // when
            FleetPlan actualFleetPlan =
                await this.vroomFleetPlanService.RetrieveFleetPlanAsync(
                    inputFleetPlanRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.Should().BeEquivalentTo(expectedFleetPlan);
        }

        private static FleetPlanRequest CreateDetailedFleetPlanRequest()
        {
            FleetPlanRequest fleetPlanRequest = CreateFleetPlanRequest();
            fleetPlanRequest.Vehicles[0].Capacities = [5, 6];

            fleetPlanRequest.Vehicles.Add(new FleetVehicle
            {
                Id = "truck",
                Start = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                End = new Coordinate { Latitude = 6.51, Longitude = 3.41 },
                Profile = RouteProfile.Trucking,
                WorkingHours = CreateTimeWindow(startHour: 8, endHour: 16),
                Capacities = [50, 60],
                Skills = ["cold", "lift"],
                MaximumStopCount = 7
            });

            FleetStop deliveryStop = fleetPlanRequest.Jobs[0].Delivery;
            deliveryStop.ServiceDuration = TimeSpan.FromSeconds(90.5);

            deliveryStop.TimeWindows =
            [
                CreateTimeWindow(startHour: 8, endHour: 9),
                CreateTimeWindow(startHour: 10, endHour: 11)
            ];

            fleetPlanRequest.Jobs[0].Amounts = [1, 2];
            fleetPlanRequest.Jobs[0].Skills = ["lift"];
            fleetPlanRequest.Jobs[0].Priority = 10;

            fleetPlanRequest.Jobs.Add(new FleetJob
            {
                Id = "return",
                Pickup = CreateFleetStop(latitude: 6.7, longitude: 3.6),
                Amounts = [3, 4]
            });

            fleetPlanRequest.Jobs.Add(new FleetJob
            {
                Id = "errand",
                Pickup = CreateFleetStop(latitude: 6.8, longitude: 3.7),
                Delivery = CreateFleetStop(latitude: 6.9, longitude: 3.8),
                Amounts = [5, 6],
                Skills = ["cold"],
                Priority = 20
            });

            fleetPlanRequest.Jobs[2].Pickup.TimeWindows = [CreateTimeWindow(startHour: 8, endHour: 9)];
            fleetPlanRequest.Jobs[2].Delivery.ServiceDuration = TimeSpan.FromMinutes(1);

            fleetPlanRequest.Jobs.Add(new FleetJob
            {
                Id = "crane",
                Delivery = CreateFleetStop(latitude: 6.6, longitude: 3.5),
                Skills = ["crane"]
            });

            fleetPlanRequest.Jobs.Add(new FleetJob
            {
                Id = "far",
                Pickup = CreateFleetStop(latitude: 7, longitude: 4),
                Delivery = CreateFleetStop(latitude: 8, longitude: 5)
            });

            return fleetPlanRequest;
        }

        private static VroomPlanRequest CreateDetailedVroomPlanRequest()
        {
            var truck = new VroomVehicle
            {
                Id = 1,
                Profile = RouteProfile.Trucking,
                Start = [3.4, 6.5],
                End = [3.41, 6.51],
                Capacity = [50, 60],
                Skills = [0, 1],
                TimeWindow = [111600, 140400],
                MaxTasks = 7
            };

            var parcel = new VroomJob
            {
                Id = 0,
                Location = [3.5, 6.6],
                Service = 91,
                Delivery = [1, 2],
                Skills = [1],
                Priority = 10,
                TimeWindows = [[111600, 115200], [118800, 122400]]
            };

            var errand = new VroomShipment
            {
                Amount = [5, 6],
                Skills = [0],
                Priority = 20,
                Pickup = new VroomShipmentStop { Id = 2, Location = [3.7, 6.8], TimeWindows = [[111600, 115200]] },
                Delivery = new VroomShipmentStop { Id = 2, Location = [3.8, 6.9], Service = 60 }
            };

            return new VroomPlanRequest
            {
                Vehicles =
                [
                    new VroomVehicle { End = [3.4, 6.5], Capacity = [5, 6], TimeWindow = [111600, 140400] },
                    truck
                ],

                Jobs =
                [
                    parcel,
                    new VroomJob { Id = 1, Location = [3.6, 6.7], Pickup = [3, 4] },
                    new VroomJob { Id = 3, Location = [3.5, 6.6], Skills = [2] }
                ],

                Shipments =
                [
                    errand,

                    new VroomShipment
                    {
                        Pickup = new VroomShipmentStop { Id = 4, Location = [4, 7] },
                        Delivery = new VroomShipmentStop { Id = 4, Location = [5, 8] }
                    }
                ],

                Options = new VroomOptions { G = true }
            };
        }

        private static FleetPlan CreateDetailedFleetPlan()
        {
            var fleetRoute = new FleetRoute
            {
                VehicleId = "truck",

                Stops =
                [
                    CreateFleetRouteStop(FleetRouteStopType.Start, null, 6.5, 3.4, second: 0),
                    CreateFleetRouteStop(FleetRouteStopType.Delivery, "parcel", 6.6, 3.5, second: 60),
                    CreateFleetRouteStop(FleetRouteStopType.Pickup, "errand", 6.8, 3.7, second: 180),
                    CreateFleetRouteStop(FleetRouteStopType.Delivery, "errand", 6.9, 3.8, second: 190),
                    CreateFleetRouteStop(FleetRouteStopType.Pickup, "return", 6.7, 3.6, second: 200),
                    CreateFleetRouteStop(FleetRouteStopType.End, null, 6.51, 3.41, second: 240)
                ],

                Path = new LineString
                {
                    Coordinates =
                    [
                        new Coordinate { Latitude = 38.5, Longitude = -120.2 },
                        new Coordinate { Latitude = 40.7, Longitude = -120.95 },
                        new Coordinate { Latitude = 43.252, Longitude = -126.453 }
                    ]
                },

                DistanceInMeters = 1200,
                Duration = TimeSpan.FromMinutes(3),
                WaitingDuration = TimeSpan.FromSeconds(30)
            };

            fleetRoute.Stops[1].ServiceDuration = TimeSpan.FromSeconds(91);
            fleetRoute.Stops[4].WaitingDuration = TimeSpan.FromSeconds(30);

            return new FleetPlan { Routes = [fleetRoute], UnassignedJobIds = ["crane", "far"] };
        }

        private static FleetRouteStop CreateFleetRouteStop(
            FleetRouteStopType type,
            string jobId,
            double latitude,
            double longitude,
            int second)
        {
            return new FleetRouteStop
            {
                Type = type,
                JobId = jobId,
                Location = new Coordinate { Latitude = latitude, Longitude = longitude },
                ArrivesAt = CreateDate(hour: 8).AddSeconds(second)
            };
        }
    }
}
