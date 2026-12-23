// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Vroom.Tests.Acceptance.Clients.FleetPlans
{
    public sealed partial class FleetPlanClientTests
    {
        [Fact]
        public async Task ShouldRetrieveFleetPlanAsync()
        {
            // given
            string json = """
                {
                  "code": 0,
                  "summary": { "cost": 240, "routes": 1, "unassigned": 2 },
                  "unassigned": [
                    { "id": 1, "location": [7.4246, 43.7384], "type": "delivery" },
                    { "id": 1, "location": [7.41, 43.73], "type": "pickup" }
                  ],
                  "routes": [
                    {
                      "vehicle": 0,
                      "cost": 240,
                      "service": 300,
                      "duration": 240,
                      "waiting_time": 60,
                      "distance": 1800,
                      "steps": [
                        {
                          "type": "start",
                          "location": [7.4246, 43.7384],
                          "service": 0,
                          "waiting_time": 0,
                          "arrival": 1003420
                        },
                        {
                          "type": "job",
                          "location": [7.4197, 43.7311],
                          "id": 0,
                          "service": 300,
                          "waiting_time": 60,
                          "job": 0,
                          "load": [0],
                          "arrival": 1003540
                        },
                        {
                          "type": "end",
                          "location": [7.4246, 43.7384],
                          "service": 0,
                          "waiting_time": 0,
                          "arrival": 1004020
                        }
                      ],
                      "geometry": "_p~iF~ps|U_ulLnnqC_mqNvxq`@"
                    }
                  ]
                }
                """;

            SetupResponse(HttpStatusCode.OK, json);

            // when
            FleetPlan actualFleetPlan =
                await this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                    CreateFleetPlanRequest(),
                    TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.UnassignedJobIds.Should().Equal("errand");
            FleetRoute actualFleetRoute = actualFleetPlan.Routes.Single();
            actualFleetRoute.VehicleId.Should().Be("van");
            actualFleetRoute.DistanceInMeters.Should().Be(1800);
            actualFleetRoute.Duration.Should().Be(TimeSpan.FromMinutes(4));
            actualFleetRoute.Path.Coordinates.Should().HaveCount(3);

            actualFleetRoute.Stops.Select(stop => stop.Type).Should().Equal(
                FleetRouteStopType.Start,
                FleetRouteStopType.Delivery,
                FleetRouteStopType.End);

            FleetRouteStop actualDelivery = actualFleetRoute.Stops[1];
            actualDelivery.JobId.Should().Be("parcel");
            actualDelivery.ArrivesAt.Should().Be(DateTimeOffset.FromUnixTimeSeconds(1003540));
            actualDelivery.WaitingDuration.Should().Be(TimeSpan.FromMinutes(1));
            actualDelivery.ServiceDuration.Should().Be(TimeSpan.FromMinutes(5));
        }

        [Fact]
        public async Task ShouldRetrieveFleetPlanWithBreakAndRouteMatrixAsync()
        {
            // given
            var depot = new Coordinate { Latitude = 43.7384, Longitude = 7.4246 };
            var shop = new Coordinate { Latitude = 43.7311, Longitude = 7.4197 };

            var truck = new FleetVehicle
            {
                Id = "truck",
                Start = depot,
                Profile = RouteProfile.Trucking,
                RouteMatrixIndex = 0,
                WorkingHours = CreateTimeWindow(startSecond: 1000000, endSecond: 1028800),

                Breaks =
                [
                    new FleetBreak
                    {
                        Duration = TimeSpan.FromMinutes(30),
                        TimeWindows = [CreateTimeWindow(startSecond: 1010000, endSecond: 1014400)]
                    }
                ]
            };

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles = [truck],
                Jobs = [new FleetJob { Id = "parcel", Delivery = new FleetStop { Location = shop } }],
                Locations = [depot, shop],
                RouteMatrices = [CreateRouteMatrix(0, 120, 180, 0)]
            };

            string requestJson = """
                {
                  "vehicles": [
                    {
                      "id": 0,
                      "profile": "matrix-0",
                      "start": [7.4246, 43.7384],
                      "start_index": 0,
                      "time_window": [1000000, 1028800],
                      "breaks": [{ "id": 0, "service": 1800, "time_windows": [[1010000, 1014400]] }]
                    }
                  ],
                  "jobs": [
                    { "id": 0, "location": [7.4197, 43.7311], "location_index": 1, "service": 0, "priority": 0 }
                  ],
                  "shipments": [],
                  "matrices": { "matrix-0": { "durations": [[0, 120], [180, 0]] } },
                  "options": { "g": false }
                }
                """;

            string json = """
                {
                  "code": 0,
                  "unassigned": [],
                  "routes": [
                    {
                      "vehicle": 0,
                      "duration": 120,
                      "waiting_time": 0,
                      "steps": [
                        { "type": "start", "location": [7.4246, 43.7384], "arrival": 1009880 },
                        { "type": "break", "id": 0, "service": 1800, "arrival": 1010000 },
                        { "type": "job", "location": [7.4197, 43.7311], "id": 0, "job": 0, "arrival": 1011920 },
                        { "type": "end", "location": [7.4197, 43.7311], "arrival": 1011920 }
                      ]
                    }
                  ]
                }
                """;

            SetupResponse(requestJson, HttpStatusCode.OK, json);

            // when
            FleetPlan actualFleetPlan =
                await this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                    fleetPlanRequest,
                    TestContext.Current.CancellationToken);

            // then
            FleetRoute actualFleetRoute = actualFleetPlan.Routes.Single();

            actualFleetRoute.Stops.Select(stop => stop.Type).Should().Equal(
                FleetRouteStopType.Start,
                FleetRouteStopType.Break,
                FleetRouteStopType.Delivery,
                FleetRouteStopType.End);

            FleetRouteStop actualBreak = actualFleetRoute.Stops[1];
            actualBreak.JobId.Should().BeNull();
            actualBreak.Location.Should().BeNull();
            actualBreak.ArrivesAt.Should().Be(DateTimeOffset.FromUnixTimeSeconds(1010000));
            actualBreak.ServiceDuration.Should().Be(TimeSpan.FromMinutes(30));
        }

        private static RouteMatrix CreateRouteMatrix(params int[] seconds)
        {
            return new RouteMatrix
            {
                Cells = seconds.Select((second, index) => new RouteMatrixCell
                {
                    OriginIndex = index / 2,
                    DestinationIndex = index % 2,
                    Duration = TimeSpan.FromSeconds(second)
                }).ToList()
            };
        }
    }
}
