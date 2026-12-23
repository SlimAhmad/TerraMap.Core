// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmTableResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<List<double?>> Durations { get; set; }
        public List<List<double?>> Distances { get; set; }
    }
}
