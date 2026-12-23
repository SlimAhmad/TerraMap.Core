// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomRoute
    {
        public int Vehicle { get; set; }
        public double Distance { get; set; }
        public long Duration { get; set; }
        public long WaitingTime { get; set; }
        public List<VroomStep> Steps { get; set; }
        public string Geometry { get; set; }
    }
}
