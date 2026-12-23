// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaLeg
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
        public List<ValhallaStep> Steps { get; set; }
    }
}
