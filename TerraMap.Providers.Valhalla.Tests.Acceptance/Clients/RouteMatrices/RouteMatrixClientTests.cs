// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Configurations;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests : IAsyncDisposable
    {
        private const string RequestJson = """
            {
              "sources": [{ "lat": 43.7384, "lon": 7.4246 }],
              "targets": [{ "lat": 43.7311, "lon": 7.4197 }, { "lat": 43.73, "lon": 7.41 }],
              "costing": "truck",
              "costing_options": { "truck": { "height": 3.8, "weight": 30, "hazmat": false } },
              "units": "kilometers"
            }
            """;

        private readonly WireMockServer wireMockServer;
        private readonly ValhallaRouteMatrixProvider valhallaRouteMatrixProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteMatrixClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var valhallaConfiguration = new ValhallaConfiguration
            {
                ServerUrl = this.wireMockServer.Url,
                UserAgent = "TerraMapTests/1.0",
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.valhallaRouteMatrixProvider = new ValhallaRouteMatrixProvider(valhallaConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteMatrixProvider = this.valhallaRouteMatrixProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.valhallaRouteMatrixProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static RouteMatrixRequest CreateRouteMatrixRequest()
        {
            return new RouteMatrixRequest
            {
                Origins = [new Coordinate { Latitude = 43.7384, Longitude = 7.4246 }],

                Destinations =
                [
                    new Coordinate { Latitude = 43.7311, Longitude = 7.4197 },
                    new Coordinate { Latitude = 43.73, Longitude = 7.41 }
                ],

                Profile = RouteProfile.Trucking,
                Vehicle = new RouteVehicle { HeightInMeters = 3.8, WeightInTonnes = 30 }
            };
        }

        private void SetupResponse(HttpStatusCode statusCode, string json)
        {
            IResponseBuilder responseBuilder = Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "application/json; charset=UTF-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/sources_to_targets")
                    .WithBody(new JsonMatcher(RequestJson))
                    .UsingPost())
                .RespondWith(responseBuilder);
        }
    }
}
