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
    }
}
