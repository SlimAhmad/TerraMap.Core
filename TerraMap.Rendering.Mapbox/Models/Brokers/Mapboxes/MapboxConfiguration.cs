// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxConfiguration
    {
        public string AccessToken { get; set; }
        public string StyleUrl { get; set; }
        public string StyleJson { get; set; }
        public Dictionary<string, ITerraMapClient> TerraMapClients { get; set; }
    }
}
