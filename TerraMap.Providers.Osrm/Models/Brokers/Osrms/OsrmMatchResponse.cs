// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmMatchResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<OsrmMatching> Matchings { get; set; }
        public List<OsrmTracepoint> Tracepoints { get; set; }
    }
}
