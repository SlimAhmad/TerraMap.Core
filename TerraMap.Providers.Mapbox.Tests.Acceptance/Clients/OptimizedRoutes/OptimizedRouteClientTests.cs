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
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.OptimizedRoutes
{
    public sealed partial class OptimizedRouteClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxOptimizedRouteProvider mapboxOptimizedRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public OptimizedRouteClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var mapboxConfiguration = new MapboxConfiguration
            {
                AccessToken = "pk.test",
                BaseUrl = this.wireMockServer.Url,
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.mapboxOptimizedRouteProvider = new MapboxOptimizedRouteProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.OptimizedRouteProvider = this.mapboxOptimizedRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxOptimizedRouteProvider.Dispose();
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
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/optimized-trips/v1/mapbox/driving/7.4246,43.7384;7.4197,43.7311;7.41,43.73")
                    .WithParam("source", "first")
                    .WithParam("roundtrip", "true")
                    .WithParam("language", "fr-FR")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
