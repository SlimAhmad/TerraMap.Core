// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Rendering.Raster.Brokers.RasterTiles
{
    internal class RasterTileBroker : IRasterTileBroker
    {
        private readonly Dictionary<string, ITerraMapClient> terraMapClients;

        public RasterTileBroker(RasterMapRendererConfiguration rasterMapRendererConfiguration) =>
            this.terraMapClients = rasterMapRendererConfiguration.TerraMapClients;

        public async ValueTask<Tile> GetTileAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return await this.terraMapClients[mapSourceId].TileClient.RetrieveTileAsync(
                tileCoordinate,
                cancellationToken);
        }

        public async ValueTask<MapCapabilities> GetMapCapabilitiesAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default)
        {
            return await this.terraMapClients[mapSourceId].CapabilityClient.RetrieveMapCapabilitiesAsync(
                cancellationToken);
        }
    }
}
