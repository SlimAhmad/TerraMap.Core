// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Tests.Acceptance.Brokers;

namespace TerraMap.Core.Tests.Acceptance.Clients.Tiles
{
    public partial class TileClientTests
    {
        [Fact]
        public async Task ShouldRetrieveTileFromMemoryCacheOnSecondCallAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expectedTile = SetupTile(inputTileCoordinate, GetDateTimeOffsetInDays(1));

            await using var storagelessClientBroker =
                new ClientBroker(tileServerUrl: this.wireMockServer.Url, timeout: TimeSpan.FromSeconds(1));

            await storagelessClientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // when
            Tile actualTile = await storagelessClientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            this.wireMockServer.LogEntries.Should().HaveCount(1);
        }

        [Fact]
        public async Task ShouldRetrieveTileFromStorageAfterRestartAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expectedTile = SetupTile(inputTileCoordinate, GetDateTimeOffsetInDays(1));
            await this.clientBroker.RetrieveTileAsync(inputTileCoordinate, TestContext.Current.CancellationToken);
            await using ClientBroker restartedClientBroker = CreateClientBroker();

            // when
            Tile actualTile = await restartedClientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            this.wireMockServer.LogEntries.Should().HaveCount(1);
        }

        [Fact]
        public async Task ShouldRetrieveTileFromProviderAgainIfTileIsExpiredAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expectedTile = SetupTile(inputTileCoordinate, GetDateTimeOffsetInDays(-1));
            await this.clientBroker.RetrieveTileAsync(inputTileCoordinate, TestContext.Current.CancellationToken);

            // when
            Tile actualTile = await this.clientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            this.wireMockServer.LogEntries.Should().HaveCount(2);
        }

        [Fact]
        public async Task ShouldRetrieveTileFromProviderIfStorageFileIsDamagedAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expectedTile = SetupTile(inputTileCoordinate, GetDateTimeOffsetInDays(1));
            byte[] damagedContent = Enumerable.Repeat<byte>(element: 42, count: 8192).ToArray();
            await File.WriteAllBytesAsync(TileStorageFilePath, damagedContent, TestContext.Current.CancellationToken);

            // when
            Tile actualTile = await this.clientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
        }
    }
}
