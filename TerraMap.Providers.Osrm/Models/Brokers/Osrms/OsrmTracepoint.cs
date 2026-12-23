// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmTracepoint
    {
        public int MatchingsIndex { get; set; }
        public double[] Location { get; set; }
        public string Name { get; set; }
    }
}
