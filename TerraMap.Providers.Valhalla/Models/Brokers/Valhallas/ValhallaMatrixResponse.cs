// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaMatrixResponse
    {
        public int? ErrorCode { get; set; }
        public string Error { get; set; }
        public List<List<ValhallaMatrixCell>> SourcesToTargets { get; set; }
    }
}
