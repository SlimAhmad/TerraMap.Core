// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Places
{
    public sealed partial class PlaceClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxPlaceProvider mapboxPlaceProvider;
        private readonly TerraMapClient terraMapClient;

        public PlaceClientTests()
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

            this.mapboxPlaceProvider = new MapboxPlaceProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.PlaceProvider = this.mapboxPlaceProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxPlaceProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static PlaceRequest CreatePlaceRequest() =>
            new PlaceRequest { Query = "museum", Center = new Coordinate { Latitude = 43.73, Longitude = 7.42 } };

        private void SetupResponse(HttpStatusCode statusCode, string json)
        {
            IResponseBuilder responseBuilder = Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/search/searchbox/v1/forward")
                    .WithParam("q", "museum")
                    .WithParam("types", "poi")
                    .WithParam("proximity", "7.42,43.73")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
