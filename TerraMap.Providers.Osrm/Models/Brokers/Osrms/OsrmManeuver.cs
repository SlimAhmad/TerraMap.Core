// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmManeuver
    {
        public double[] Location { get; set; }
        public string Type { get; set; }
        public string Modifier { get; set; }
        public int? Exit { get; set; }
    }
}
