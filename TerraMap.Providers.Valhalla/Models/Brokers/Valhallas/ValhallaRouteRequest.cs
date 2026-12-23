// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaRouteRequest
    {
        public List<ValhallaLocation> Locations { get; set; }
        public string Costing { get; set; }
        public ValhallaCostingOptions CostingOptions { get; set; }
        public int Alternates { get; set; }
        public string Language { get; set; }
        public string Format { get; set; }
        public string ShapeFormat { get; set; }
    }
}
