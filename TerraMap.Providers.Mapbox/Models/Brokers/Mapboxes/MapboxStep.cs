// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxStep
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public string Name { get; set; }
        public MapboxGeometry Geometry { get; set; }
        public MapboxManeuver Maneuver { get; set; }
    }
}
