// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxFeatureContext
    {
        public MapboxContextPart Address { get; set; }
        public MapboxContextPart Street { get; set; }
        public MapboxContextPart Postcode { get; set; }
        public MapboxContextPart Locality { get; set; }
        public MapboxContextPart Place { get; set; }
        public MapboxContextPart Region { get; set; }
        public MapboxContextPart Country { get; set; }
    }
}
