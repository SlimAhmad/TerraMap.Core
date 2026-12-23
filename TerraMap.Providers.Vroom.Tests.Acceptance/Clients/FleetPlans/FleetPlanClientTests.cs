// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Vroom.Models.Configurations;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Vroom.Tests.Acceptance.Clients.FleetPlans
{
    public sealed partial class FleetPlanClientTests : IAsyncDisposable
    {
        private const string RequestJson = """
            {
              "vehicles": [
                {
                  "id": 0,
                  "profile": "car",
                  "start": [7.4246, 43.7384],
                  "end": [7.4246, 43.7384],
                  "capacity": [10],
                  "skills": [0],
                  "time_window": [1000000, 1028800],
                  "max_tasks": 4
                }
              ],
              "jobs": [
                {
                  "id": 0,
                  "location": [7.4197, 43.7311],
                  "service": 300,
                  "delivery": [2],
                  "skills": [0],
                  "priority": 5,
                  "time_windows": [[1003600, 1007200]]
                }
              ],
              "shipments": [
                {
                  "amount": [3],
                  "priority": 0,
                  "pickup": { "id": 1, "location": [7.41, 43.73], "service": 0 },
                  "delivery": { "id": 1, "location": [7.4246, 43.7384], "service": 0 }
                }
              ],
              "options": { "g": true }
            }
            """;

        private readonly WireMockServer wireMockServer;
        private readonly VroomFleetPlanProvider vroomFleetPlanProvider;
        private readonly TerraMapClient terraMapClient;

        public FleetPlanClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var vroomConfiguration = new VroomConfiguration
            {
                ServerUrl = this.wireMockServer.Url,
                UserAgent = "TerraMapTests/1.0",
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.vroomFleetPlanProvider = new VroomFleetPlanProvider(vroomConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.FleetPlanProvider = this.vroomFleetPlanProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.vroomFleetPlanProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static FleetPlanRequest CreateFleetPlanRequest()
        {
            var depot = new Coordinate { Latitude = 43.7384, Longitude = 7.4246 };

            var van = new FleetVehicle
            {
                Id = "van",
                Start = depot,
                End = depot,
                Profile = RouteProfile.Driving,
                WorkingHours = CreateTimeWindow(startSecond: 1000000, endSecond: 1028800),
                Capacities = [10],
                Skills = ["cold"],
                MaximumStopCount = 4
            };

            var parcel = new FleetJob
            {
                Id = "parcel",

                Delivery = new FleetStop
                {
                    Location = new Coordinate { Latitude = 43.7311, Longitude = 7.4197 },
                    ServiceDuration = TimeSpan.FromMinutes(5),
                    TimeWindows = [CreateTimeWindow(startSecond: 1003600, endSecond: 1007200)]
                },

                Amounts = [2],
                Skills = ["cold"],
                Priority = 5
            };

            var errand = new FleetJob
            {
                Id = "errand",
                Pickup = new FleetStop { Location = new Coordinate { Latitude = 43.73, Longitude = 7.41 } },
                Delivery = new FleetStop { Location = depot },
                Amounts = [3]
            };

            return new FleetPlanRequest { Vehicles = [van], Jobs = [parcel, errand] };
        }

        private static TimeWindow CreateTimeWindow(long startSecond, long endSecond)
        {
            return new TimeWindow
            {
                Start = DateTimeOffset.FromUnixTimeSeconds(startSecond),
                End = DateTimeOffset.FromUnixTimeSeconds(endSecond)
            };
        }

        private void SetupResponse(HttpStatusCode statusCode, string json) =>
            SetupResponse(RequestJson, statusCode, json);

        private void SetupResponse(string requestJson, HttpStatusCode statusCode, string json)
        {
            IResponseBuilder responseBuilder = Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "application/json; charset=UTF-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/")
                    .WithBody(new JsonMatcher(requestJson))
                    .UsingPost())
                .RespondWith(responseBuilder);
        }
    }
}
