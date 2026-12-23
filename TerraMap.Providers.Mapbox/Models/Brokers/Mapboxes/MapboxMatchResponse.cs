// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxMatchResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<MapboxMatching> Matchings { get; set; }
        public List<MapboxTracepoint> Tracepoints { get; set; }
    }
}
