// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaManeuver
    {
        public double[] Location { get; set; }
        public string Type { get; set; }
        public string Modifier { get; set; }
        public int? Exit { get; set; }
        public string Instruction { get; set; }
    }
}
