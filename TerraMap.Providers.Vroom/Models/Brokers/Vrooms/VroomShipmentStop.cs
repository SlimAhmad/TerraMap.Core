// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomShipmentStop
    {
        public int Id { get; set; }
        public double[] Location { get; set; }
        public int? LocationIndex { get; set; }
        public int Service { get; set; }
        public List<long[]> TimeWindows { get; set; }
    }
}
