// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Vroom.Models.Brokers.Vrooms
{
    internal class VroomBreak
    {
        public int Id { get; set; }
        public int Service { get; set; }
        public List<long[]> TimeWindows { get; set; }
    }
}
