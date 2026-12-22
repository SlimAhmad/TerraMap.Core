// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Tests.Acceptance.Brokers;

namespace TerraMap.Core.Tests.Acceptance.Clients.Capabilities
{
    public class CapabilityClientTests
    {
        [Fact]
        public async Task ShouldRetrieveMapCapabilitiesAsync()
        {
            // given
            await using var clientBroker = new ClientBroker(
                tileServerUrl: "http://localhost",
                timeout: TimeSpan.FromSeconds(1));

            var expectedMapCapabilities = new MapCapabilities
            {
                TileProviderName = "WireMock",

                Tiles = new TileCapabilities
                {
                    MinimumZoom = 0,
                    MaximumZoom = 19,
                    TileSize = 256,
                    IsPersistentCachingAllowed = true,
                    IsOfflineDownloadAllowed = false,
                    Attribution = "WireMock contributors"
                }
            };

            // when
            MapCapabilities actualMapCapabilities =
                await clientBroker.RetrieveMapCapabilitiesAsync(TestContext.Current.CancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);
        }

        [Fact]
        public async Task ShouldRetrieveEmptyMapCapabilitiesIfNoProviderIsRegisteredAsync()
        {
            // given
            await using var terraMapClient = new TerraMapClient(new TerraMapConfiguration());
            var expectedMapCapabilities = new MapCapabilities();

            // when
            MapCapabilities actualMapCapabilities =
                await terraMapClient.CapabilityClient.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);
        }
    }
}
