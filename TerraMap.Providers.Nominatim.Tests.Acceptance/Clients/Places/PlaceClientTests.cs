// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Nominatim.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Nominatim.Tests.Acceptance.Clients.Places
{
    public sealed partial class PlaceClientTests : IAsyncDisposable
    {
        private const string UserAgent = "TerraMapTests/1.0";
        private readonly WireMockServer wireMockServer;
        private readonly NominatimAddressProvider nominatimAddressProvider;
        private readonly NominatimPlaceProvider nominatimPlaceProvider;
        private readonly TerraMapClient terraMapClient;

        public PlaceClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = this.wireMockServer.Url + "/",
                UserAgent = UserAgent,
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.nominatimAddressProvider = new NominatimAddressProvider(nominatimConfiguration);
            this.nominatimPlaceProvider = new NominatimPlaceProvider(nominatimConfiguration);

            var terraMapConfiguration = new TerraMapConfiguration
            {
                AddressProvider = this.nominatimAddressProvider,
                PlaceProvider = this.nominatimPlaceProvider
            };

            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.nominatimAddressProvider.Dispose();
            this.nominatimPlaceProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private void SetupSearchResponse(string layer, IResponseBuilder responseBuilder)
        {
            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/search")
                    .WithParam("format", "jsonv2")
                    .WithParam("addressdetails", "1")
                    .WithParam("layer", layer)
                    .UsingGet())
                .RespondWith(responseBuilder);
        }

        private static IResponseBuilder CreateJsonResponse(string json)
        {
            return Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json; charset=utf-8")
                .WithBody(json);
        }
    }
}
