// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomVehicle
    {
        public int Id { get; set; }
        public RouteProfile Profile { get; set; }
        public double[] Start { get; set; }
        public double[] End { get; set; }
        public List<int> Capacity { get; set; }
        public List<int> Skills { get; set; }
        public long[] TimeWindow { get; set; }
        public int? MaxTasks { get; set; }
    }
}
