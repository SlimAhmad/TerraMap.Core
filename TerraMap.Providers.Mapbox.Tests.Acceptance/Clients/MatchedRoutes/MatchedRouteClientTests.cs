// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.MatchedRoutes
{
    public sealed partial class MatchedRouteClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxMatchedRouteProvider mapboxMatchedRouteProvider;
        private readonly TerraMapClient terraMapClient;

        public MatchedRouteClientTests()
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

            this.mapboxMatchedRouteProvider = new MapboxMatchedRouteProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.MatchedRouteProvider = this.mapboxMatchedRouteProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxMatchedRouteProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static MatchedRouteRequest CreateMatchedRouteRequest()
        {
            DateTimeOffset startedAt = DateTimeOffset.FromUnixTimeSeconds(1798012800);

            var matchedRouteRequest = new MatchedRouteRequest
            {
                Points =
                [
                    CreateTracePoint(43.7384, 7.4246, startedAt),
                    CreateTracePoint(43.7311, 7.4197, startedAt.AddSeconds(10))
                ],

                Profile = RouteProfile.Driving
            };

            matchedRouteRequest.Points[1].AccuracyInMeters = 80;

            return matchedRouteRequest;
        }

        private static TracePoint CreateTracePoint(
            double latitude,
            double longitude,
            DateTimeOffset recordedAt)
        {
            return new TracePoint
            {
                Coordinate = new Coordinate { Latitude = latitude, Longitude = longitude },
                RecordedAt = recordedAt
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
                    .WithPath("/matching/v5/mapbox/driving/7.4246,43.7384;7.4197,43.7311")
                    .WithParam("overview", "full")
                    .WithParam("geometries", "geojson")
                    .WithParam("timestamps", "1798012800;1798012810")
                    .WithParam("radiuses", "5;50")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
