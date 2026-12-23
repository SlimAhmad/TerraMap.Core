// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaMatrixRequest
    {
        public List<ValhallaLocation> Sources { get; set; }
        public List<ValhallaLocation> Targets { get; set; }
        public string Costing { get; set; }
        public ValhallaCostingOptions CostingOptions { get; set; }
        public string Units { get; set; }
    }
}
