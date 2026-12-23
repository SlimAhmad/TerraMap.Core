// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaStep
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public string Name { get; set; }
        public ValhallaGeometry Geometry { get; set; }
        public ValhallaManeuver Maneuver { get; set; }
    }
}
