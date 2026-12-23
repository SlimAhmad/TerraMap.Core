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
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxRouteMatrixProvider mapboxRouteMatrixProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteMatrixClientTests()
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

            this.mapboxRouteMatrixProvider = new MapboxRouteMatrixProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteMatrixProvider = this.mapboxRouteMatrixProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxRouteMatrixProvider.Dispose();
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

                Profile = RouteProfile.Driving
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
                    .WithPath("/directions-matrix/v1/mapbox/driving/7.4246,43.7384;7.4197,43.7311;7.41,43.73")
                    .WithParam("sources", "0")
                    .WithParam("destinations", "1;2")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
