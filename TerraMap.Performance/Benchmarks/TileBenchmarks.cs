// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.IO;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.Data.Sqlite;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Performance.Brokers;

namespace TerraMap.Performance.Benchmarks
{
    public class TileBenchmarks
    {
        private const int RegionZoom = 14;
        private readonly TileCoordinate warmTileCoordinate = new TileCoordinate { Zoom = 10, X = 1, Y = 1 };
        private string storageFilePath;
        private TerraMapClient memoryTerraMapClient;
        private TerraMapClient diskTerraMapClient;
        private int nextTile;

        [GlobalSetup]
        public async Task SetupAsync()
        {
            this.storageFilePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            this.memoryTerraMapClient = CreateTerraMapClient(memoryCacheSizeInBytes: 64 * 1024 * 1024);

            // Too small for any tile, so every tile comes from the disk.
            this.diskTerraMapClient = CreateTerraMapClient(memoryCacheSizeInBytes: 1);
            await this.memoryTerraMapClient.TileClient.RetrieveTileAsync(this.warmTileCoordinate);
            await this.diskTerraMapClient.TileClient.RetrieveTileAsync(this.warmTileCoordinate);
        }

        [Benchmark(Description = "Tile that isn't cached yet")]
        public ValueTask<Tile> RetrieveNewTileAsync()
        {
            this.nextTile++;

            return this.memoryTerraMapClient.TileClient.RetrieveTileAsync(
                new TileCoordinate { Zoom = 19, X = this.nextTile % 500_000, Y = this.nextTile / 500_000 });
        }

        [Benchmark(Description = "Tile from memory")]
        public ValueTask<Tile> RetrieveTileFromMemoryAsync() =>
            this.memoryTerraMapClient.TileClient.RetrieveTileAsync(this.warmTileCoordinate);

        [Benchmark(Description = "Tile from disk")]
        public ValueTask<Tile> RetrieveTileFromDiskAsync() =>
            this.diskTerraMapClient.TileClient.RetrieveTileAsync(this.warmTileCoordinate);

        [Benchmark(Description = "Offline region of 1,000 tiles")]
        [InvocationCount(1)]
        public async Task DownloadOfflineRegionAsync()
        {
            double degreesPerTile = 360.0 / (1 << RegionZoom);
            this.nextTile++;

            var offlineRegion = new OfflineRegion
            {
                Id = Guid.NewGuid(),
                Name = "Region",
                Bounds = new CoordinateBounds
                {
                    South = 0.001,
                    West = this.nextTile % 100 + 0.001,
                    North = degreesPerTile * 20 - 0.001,
                    East = this.nextTile % 100 + degreesPerTile * 50 - 0.001
                },
                MinimumZoom = RegionZoom,
                MaximumZoom = RegionZoom
            };

            await this.diskTerraMapClient.OfflineRegionClient.DownloadOfflineRegionAsync(offlineRegion, progress: null);
        }

        [GlobalCleanup]
        public async Task CleanUpAsync()
        {
            await this.memoryTerraMapClient.DisposeAsync();
            await this.diskTerraMapClient.DisposeAsync();
            SqliteConnection.ClearAllPools();
            File.Delete(this.storageFilePath);
        }

        private TerraMapClient CreateTerraMapClient(long memoryCacheSizeInBytes)
        {
            return new TerraMapClient(new TerraMapConfiguration
            {
                TileProvider = new LocalTileProvider(),
                TileMemoryCacheSizeInBytes = memoryCacheSizeInBytes,
                TileStorageFilePath = this.storageFilePath
            });
        }
    }
}
