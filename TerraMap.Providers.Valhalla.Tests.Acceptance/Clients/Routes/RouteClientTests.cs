// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Configurations;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests : IAsyncDisposable
    {
        private const string UserAgent = "TerraMapTests/1.0";

        private const string RequestJson = """
            {
              "locations": [{ "lat": 43.7384, "lon": 7.4246 }, { "lat": 43.7311, "lon": 7.4197 }],
              "costing": "auto",
              "alternates": 2,
              "language": "fr-FR",
              "format": "osrm",
              "shape_format": "geojson"
            }
            """;

        private readonly WireMockServer wireMockServer;
        private readonly ValhallaRouteProvider valhallaRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var valhallaConfiguration = new ValhallaConfiguration
            {
                ServerUrl = this.wireMockServer.Url + "/",
                UserAgent = UserAgent,
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.valhallaRouteProvider = new ValhallaRouteProvider(valhallaConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = this.valhallaRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.valhallaRouteProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static RouteRequest CreateRouteRequest()
        {
            return new RouteRequest
            {
                Waypoints =
                [
                    new Coordinate { Latitude = 43.7384, Longitude = 7.4246 },
                    new Coordinate { Latitude = 43.7311, Longitude = 7.4197 }
                ],

                Profile = RouteProfile.Driving,
                IsAlternativesIncluded = true,
                Language = "fr-FR"
            };
        }

        private void SetupResponse(IResponseBuilder responseBuilder, string requestJson = RequestJson)
        {
            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/route")
                    .WithBody(new JsonMatcher(requestJson))
                    .UsingPost())
                .RespondWith(responseBuilder);
        }

        private static IResponseBuilder CreateJsonResponse(HttpStatusCode statusCode, string json)
        {
            return Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "application/json; charset=UTF-8")
                .WithBody(json);
        }
    }
}
