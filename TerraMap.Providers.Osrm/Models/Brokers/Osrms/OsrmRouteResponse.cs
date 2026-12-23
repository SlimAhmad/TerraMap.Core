// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Osrm.Models.Brokers.Osrms
{
    internal class OsrmRouteResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<OsrmRoute> Routes { get; set; }
    }
}
