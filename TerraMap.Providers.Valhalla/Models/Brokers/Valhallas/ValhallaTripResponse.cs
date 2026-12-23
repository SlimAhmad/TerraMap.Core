// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaTripResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<ValhallaRoute> Routes { get; set; }
        public List<ValhallaTripWaypoint> Waypoints { get; set; }
    }
}
