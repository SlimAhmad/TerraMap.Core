// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxTableResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<List<double?>> Durations { get; set; }
        public List<List<double?>> Distances { get; set; }
    }
}
