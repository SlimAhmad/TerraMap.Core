// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Tests.Acceptance.Brokers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace TerraMap.Core.Tests.Acceptance.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests
    {
        [Fact]
        public async Task ShouldDownloadOfflineRegionAndUseItWithoutNetworkAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion inputOfflineRegion = CreateWorldRegion(maximumZoom: 1);
            SetupTiles(expiresDate: DateTimeOffset.UtcNow.AddSeconds(1));

            // when
            OfflineRegion actualOfflineRegion =
                await this.clientBroker.DownloadOfflineRegionAsync(inputOfflineRegion, cancellationToken);

            this.wireMockServer.Reset();

            this.wireMockServer
                .Given(Request.Create().UsingGet())
                .RespondWith(Response.Create().WithStatusCode(503));

            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            await using ClientBroker restartedClientBroker = CreateClientBroker();

            Tile actualTile = await restartedClientBroker.RetrieveTileAsync(
                new TileCoordinate { Zoom = 1, X = 1, Y = 0 },
                cancellationToken);

            List<OfflineRegion> actualOfflineRegions =
                await restartedClientBroker.RetrieveAllOfflineRegionsAsync(cancellationToken);

            // then
            actualOfflineRegion.TileCount.Should().Be(5);
            actualOfflineRegion.DownloadedTileCount.Should().Be(5);
            actualTile.Content.Should().NotBeEmpty();
            actualOfflineRegions.Should().ContainSingle().Which.Should().BeEquivalentTo(actualOfflineRegion);
        }

        [Fact]
        public async Task ShouldContinueDownloadOfOfflineRegionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion inputOfflineRegion = CreateWorldRegion(maximumZoom: 0);
            SetupTiles(expiresDate: DateTimeOffset.UtcNow.AddDays(1));
            await this.clientBroker.DownloadOfflineRegionAsync(inputOfflineRegion, cancellationToken);
            inputOfflineRegion.MaximumZoom = 1;

            // when
            OfflineRegion actualOfflineRegion =
                await this.clientBroker.DownloadOfflineRegionAsync(inputOfflineRegion, cancellationToken);

            // then
            actualOfflineRegion.DownloadedTileCount.Should().Be(5);
            TileRequestCount.Should().Be(5);
        }

        [Fact]
        public async Task ShouldRemoveOfflineRegionByIdAndKeepSharedTilesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion smallOfflineRegion = CreateWorldRegion(maximumZoom: 0);
            OfflineRegion largeOfflineRegion = CreateWorldRegion(maximumZoom: 1);
            SetupTiles(expiresDate: DateTimeOffset.UtcNow.AddDays(1));
            await this.clientBroker.DownloadOfflineRegionAsync(smallOfflineRegion, cancellationToken);
            await this.clientBroker.DownloadOfflineRegionAsync(largeOfflineRegion, cancellationToken);

            // when
            await this.clientBroker.RemoveOfflineRegionByIdAsync(largeOfflineRegion.Id, cancellationToken);

            // then
            List<OfflineRegion> actualOfflineRegions =
                await this.clientBroker.RetrieveAllOfflineRegionsAsync(cancellationToken);

            actualOfflineRegions.Should().ContainSingle().Which.Id.Should().Be(smallOfflineRegion.Id);
            await this.clientBroker.DownloadOfflineRegionAsync(largeOfflineRegion, cancellationToken);
            TileRequestCount.Should().Be(9);
        }
    }
}
