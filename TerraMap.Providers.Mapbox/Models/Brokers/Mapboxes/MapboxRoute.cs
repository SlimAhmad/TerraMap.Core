// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxRoute
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public MapboxGeometry Geometry { get; set; }
        public List<MapboxLeg> Legs { get; set; }
    }
}
