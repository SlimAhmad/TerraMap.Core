// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomShipment
    {
        public List<int> Amount { get; set; }
        public List<int> Skills { get; set; }
        public int Priority { get; set; }
        public VroomShipmentStop Pickup { get; set; }
        public VroomShipmentStop Delivery { get; set; }
    }
}
