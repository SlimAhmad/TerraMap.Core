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
using TerraMap.Providers.Osrm.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.Routes
{
    public sealed partial class RouteClientTests : IAsyncDisposable
    {
        private const string UserAgent = "TerraMapTests/1.0";
        private readonly WireMockServer wireMockServer;
        private readonly OsrmRouteProvider osrmRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var osrmConfiguration = new OsrmConfiguration
            {
                UserAgent = UserAgent,
                Timeout = TimeSpan.FromSeconds(1)
            };

            osrmConfiguration.ServerUrls[RouteProfile.Driving] = this.wireMockServer.Url + "/";
            this.osrmRouteProvider = new OsrmRouteProvider(osrmConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = this.osrmRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.osrmRouteProvider.Dispose();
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
                IsAlternativesIncluded = true
            };
        }

        private void SetupResponse(IResponseBuilder responseBuilder)
        {
            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/route/v1/driving/7.4246,43.7384;7.4197,43.7311")
                    .WithParam("overview", "full")
                    .WithParam("geometries", "geojson")
                    .WithParam("steps", "true")
                    .WithParam("alternatives", "true")
                    .UsingGet())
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
