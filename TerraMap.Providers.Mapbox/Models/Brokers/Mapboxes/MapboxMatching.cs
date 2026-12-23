// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxMatching
    {
        public double Confidence { get; set; }
        public double Distance { get; set; }
        public double Duration { get; set; }
        public MapboxGeometry Geometry { get; set; }
    }
}
