// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmRoute
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public OsrmGeometry Geometry { get; set; }
        public List<OsrmLeg> Legs { get; set; }
    }
}
