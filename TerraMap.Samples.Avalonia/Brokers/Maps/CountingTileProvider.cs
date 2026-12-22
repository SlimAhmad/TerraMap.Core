// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Samples.Avalonia.Brokers.Maps
{
    /// <summary>
    /// Counts the tiles that come from the server, to show what the caches save.
    /// </summary>
    public class CountingTileProvider : ITileProvider
    {
        private readonly ITileProvider tileProvider;
        private int requestCount;

        public CountingTileProvider(ITileProvider tileProvider) =>
            this.tileProvider = tileProvider;

        public event EventHandler Requested;

        public string Name => this.tileProvider.Name;
        public TileCapabilities Capabilities => this.tileProvider.Capabilities;
        public int RequestCount => this.requestCount;

        public ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref this.requestCount);
            Requested?.Invoke(this, EventArgs.Empty);

            return this.tileProvider.GetTileAsync(tileCoordinate, cancellationToken);
        }
    }
}
