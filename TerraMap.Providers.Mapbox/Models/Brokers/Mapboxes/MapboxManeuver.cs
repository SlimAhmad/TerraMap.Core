// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxManeuver
    {
        public double[] Location { get; set; }
        public string Type { get; set; }
        public string Modifier { get; set; }
        public int? Exit { get; set; }
        public string Instruction { get; set; }
    }
}
