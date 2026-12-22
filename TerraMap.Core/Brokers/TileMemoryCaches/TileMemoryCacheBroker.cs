// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Core.Brokers.TileMemoryCaches
{
    internal sealed class TileMemoryCacheBroker : ITileMemoryCacheBroker, IDisposable
    {
        private readonly MemoryCache memoryCache;

        public TileMemoryCacheBroker(TerraMapConfiguration terraMapConfiguration)
        {
            var memoryCacheOptions = new MemoryCacheOptions();
            memoryCacheOptions.SizeLimit = terraMapConfiguration.TileMemoryCacheSizeInBytes;
            this.memoryCache = new MemoryCache(memoryCacheOptions);
        }

        public async ValueTask<Tile> SetTileAsync(Tile tile, CancellationToken cancellationToken = default)
        {
            var memoryCacheEntryOptions = new MemoryCacheEntryOptions();
            memoryCacheEntryOptions.Size = tile.Content.Length;

            return this.memoryCache.Set(CreateKey(tile.Coordinate), tile, memoryCacheEntryOptions);
        }

        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return this.memoryCache.Get<Tile>(CreateKey(tileCoordinate));
        }

        public void Dispose() =>
            this.memoryCache.Dispose();

        private static (int Zoom, long X, long Y) CreateKey(TileCoordinate tileCoordinate) =>
            (tileCoordinate.Zoom, tileCoordinate.X, tileCoordinate.Y);
    }
}
