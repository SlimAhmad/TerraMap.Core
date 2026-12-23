// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Osrm.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Types;

namespace TerraMap.Providers.Osrm.Tests.Acceptance.Clients.RouteMatrices
{
    public sealed partial class RouteMatrixClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly OsrmRouteMatrixProvider osrmRouteMatrixProvider;
        private readonly TerraMapClient terraMapClient;

        public RouteMatrixClientTests()
        {
            var wireMockServerSettings = new WireMockServerSettings();

            // Otherwise the server splits values such as 1;2.
            wireMockServerSettings.QueryParameterMultipleValueSupport =
                QueryParameterMultipleValueSupport.Ampersand;

            this.wireMockServer = WireMockServer.Start(wireMockServerSettings);

            var osrmConfiguration = new OsrmConfiguration
            {
                UserAgent = "TerraMapTests/1.0",
                Timeout = TimeSpan.FromSeconds(5)
            };

            osrmConfiguration.ServerUrls[RouteProfile.Driving] = this.wireMockServer.Url;
            this.osrmRouteMatrixProvider = new OsrmRouteMatrixProvider(osrmConfiguration);
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteMatrixProvider = this.osrmRouteMatrixProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.osrmRouteMatrixProvider.Dispose();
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
                .WithHeader("Content-Type", "application/json; charset=UTF-8")
                .WithBody(json);

            this.wireMockServer
                .Given(Request.Create()
                    .WithPath("/table/v1/driving/7.4246,43.7384;7.4197,43.7311;7.41,43.73")
                    .WithParam("sources", "0")
                    .WithParam("destinations", "1;2")
                    .UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
