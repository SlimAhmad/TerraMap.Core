// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxTripResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<MapboxRoute> Trips { get; set; }
        public List<MapboxTripWaypoint> Waypoints { get; set; }
    }
}
