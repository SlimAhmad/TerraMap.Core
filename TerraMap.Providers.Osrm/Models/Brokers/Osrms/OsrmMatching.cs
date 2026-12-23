// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmMatching
    {
        public double Confidence { get; set; }
        public double Distance { get; set; }
        public double Duration { get; set; }
        public OsrmGeometry Geometry { get; set; }
    }
}
