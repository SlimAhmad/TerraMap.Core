// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Models.Brokers.WebMaps
{
    internal class WebMapConfiguration
    {
        public string BridgePath { get; set; }
        public string LibraryUrl { get; set; }
        public string AccessToken { get; set; }
        public string StyleUrl { get; set; }
        public string StyleJson { get; set; }
        public List<MapStyle> MapStyles { get; set; }
        public MapStyleOptions StyleOptions { get; set; }
        public Dictionary<string, ITerraMapClient> TerraMapClients { get; set; }
    }
}
