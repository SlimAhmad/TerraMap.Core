// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxSuggestion
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string FullAddress { get; set; }
        public string Description { get; set; }
        public List<string> PoiCategory { get; set; }
        public double? Distance { get; set; }

        // Mapbox also suggests other searches, such as a category or a better spelling.
        public bool IsPlace { get; set; }
    }
}
