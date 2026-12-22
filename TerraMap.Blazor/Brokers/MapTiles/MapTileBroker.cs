// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Blazor.Brokers.MapTiles
{
    internal class MapTileBroker : IMapTileBroker
    {
        private readonly Dictionary<string, ITerraMapClient> terraMapClients;

        public MapTileBroker(MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration) =>
            this.terraMapClients = mapLibreWebMapRendererConfiguration.TerraMapClients;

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
