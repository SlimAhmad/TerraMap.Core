// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomVehicle
    {
        public int Id { get; set; }
        public VroomProfile Profile { get; set; }
        public double[] Start { get; set; }
        public int? StartIndex { get; set; }
        public double[] End { get; set; }
        public int? EndIndex { get; set; }
        public List<int> Capacity { get; set; }
        public List<int> Skills { get; set; }
        public long[] TimeWindow { get; set; }
        public List<VroomBreak> Breaks { get; set; }
        public int? MaxTasks { get; set; }
    }
}
