// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Valhalla.Models.Configurations;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Valhalla.Tests.Acceptance.Clients.OptimizedRoutes
{
    public sealed partial class OptimizedRouteClientTests : IAsyncDisposable
    {
        private const string RequestJson = """
            {
              "locations": [
                { "lat": 43.7384, "lon": 7.4246 },
                { "lat": 43.7311, "lon": 7.4197 },
                { "lat": 43.73, "lon": 7.41 },
                { "lat": 43.7384, "lon": 7.4246 }
              ],
              "costing": "auto",
              "alternates": 0,
              "language": "fr-FR",
              "format": "osrm",
              "shape_format": "geojson"
            }
            """;

        private readonly WireMockServer wireMockServer;
        private readonly ValhallaOptimizedRouteProvider valhallaOptimizedRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public OptimizedRouteClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var valhallaConfiguration = new ValhallaConfiguration
            {
                ServerUrl = this.wireMockServer.Url,
                UserAgent = "TerraMapTests/1.0",
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.valhallaOptimizedRouteProvider = new ValhallaOptimizedRouteProvider(valhallaConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.OptimizedRouteProvider = this.valhallaOptimizedRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.valhallaOptimizedRouteProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static OptimizedRouteRequest CreateOptimizedRouteRequest()
        {
            return new OptimizedRouteRequest
            {
                Stops =
                [
                    new Coordinate { Latitude = 43.7384, Longitude = 7.4246 },
                    new Coordinate { Latitude = 43.7311, Longitude = 7.4197 },
                    new Coordinate { Latitude = 43.73, Longitude = 7.41 }
                ],

                Profile = RouteProfile.Driving,
                IsRoundTrip = true,
                Language = "fr-FR"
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
                    .WithPath("/optimized_route")
                    .WithBody(new JsonMatcher(RequestJson))
                    .UsingPost())
                .RespondWith(responseBuilder);
        }
    }
}
