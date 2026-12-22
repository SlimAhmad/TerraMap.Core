// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Brokers.Tiles
{
    internal class TileBroker : ITileBroker
    {
        private readonly ITileProvider tileProvider;

        public TileBroker(ITileProvider tileProvider = null) =>
            this.tileProvider = tileProvider;

        public async ValueTask<TileCapabilities> GetTileCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.tileProvider?.Capabilities;
        }

        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return await this.tileProvider.GetTileAsync(tileCoordinate, cancellationToken);
        }
    }
}
