// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomPlanRequest
    {
        public List<VroomVehicle> Vehicles { get; set; }
        public List<VroomJob> Jobs { get; set; }
        public List<VroomShipment> Shipments { get; set; }
        public Dictionary<string, VroomMatrix> Matrices { get; set; }
        public VroomOptions Options { get; set; }
    }
}
