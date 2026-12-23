// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance.Clients.Addresses
{
    public sealed partial class AddressClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly MapboxAddressProvider mapboxAddressProvider;
        private readonly TerraMapClient terraMapClient;

        public AddressClientTests()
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

            this.mapboxAddressProvider = new MapboxAddressProvider(mapboxConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.AddressProvider = this.mapboxAddressProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.mapboxAddressProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static AddressRequest CreateAddressRequest() =>
            new AddressRequest { Query = "1 Place du Palais & Co", CountryCodes = ["MC"] };

        private void SetupResponse(HttpStatusCode statusCode, string json)
        {
            IResponseBuilder responseBuilder = Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/search/geocode/v6/forward")
                    .WithParam("q", "1 Place du Palais & Co")
                    .WithParam("autocomplete", "false")
                    .WithParam("country", "mc")
                    .WithParam("access_token", "pk.test")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
