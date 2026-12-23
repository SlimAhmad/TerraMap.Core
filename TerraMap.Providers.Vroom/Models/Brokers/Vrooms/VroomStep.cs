// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomStep
    {
        public string Type { get; set; }
        public int? Id { get; set; }
        public double[] Location { get; set; }
        public long Arrival { get; set; }
        public long WaitingTime { get; set; }
        public long Service { get; set; }
    }
}
