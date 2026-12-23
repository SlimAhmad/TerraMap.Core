// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomJob
    {
        public int Id { get; set; }
        public double[] Location { get; set; }
        public int? LocationIndex { get; set; }
        public int Service { get; set; }
        public List<int> Delivery { get; set; }
        public List<int> Pickup { get; set; }
        public List<int> Skills { get; set; }
        public int Priority { get; set; }
        public List<long[]> TimeWindows { get; set; }
    }
}
