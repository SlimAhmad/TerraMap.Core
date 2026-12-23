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
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxRouteProvider mapboxRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteClientTests()
        {
            var wireMockServerSettings = new WireMockServerSettings();

            // Otherwise the server splits values such as 1;2.
            wireMockServerSettings.QueryParameterMultipleValueSupport =
                QueryParameterMultipleValueSupport.Ampersand;

            this.wireMockServer = WireMockServer.Start(wireMockServerSettings);

            var mapboxConfiguration = new MapboxConfiguration
            {
                AccessToken = "pk.test",
                BaseUrl = this.wireMockServer.Url,
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.mapboxRouteProvider = new MapboxRouteProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = this.mapboxRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxRouteProvider.Dispose();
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
                Language = "fr"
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
                    .WithPath("/directions/v5/mapbox/driving/7.4246,43.7384;7.4197,43.7311")
                    .WithParam("overview", "full")
                    .WithParam("geometries", "geojson")
                    .WithParam("steps", "true")
                    .WithParam("alternatives", "true")
                    .WithParam("language", "fr")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
