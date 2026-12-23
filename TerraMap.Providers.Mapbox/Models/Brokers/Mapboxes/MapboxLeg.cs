// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxLeg
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public List<MapboxStep> Steps { get; set; }
    }
}
