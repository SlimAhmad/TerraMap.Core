// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmLeg
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public List<OsrmStep> Steps { get; set; }
    }
}
