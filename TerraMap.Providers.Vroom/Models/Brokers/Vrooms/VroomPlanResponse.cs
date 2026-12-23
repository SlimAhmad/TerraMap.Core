// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomPlanResponse
    {
        public int Code { get; set; }
        public string Error { get; set; }
        public List<VroomUnassignedJob> Unassigned { get; set; }
        public List<VroomRoute> Routes { get; set; }
    }
}
