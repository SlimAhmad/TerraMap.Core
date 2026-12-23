// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxSearch
    {
        public string Query { get; set; }
        public string BoundingBox { get; set; }
        public string Proximity { get; set; }
        public string CountryCodes { get; set; }
        public string Language { get; set; }
        public int Limit { get; set; }
    }
}
