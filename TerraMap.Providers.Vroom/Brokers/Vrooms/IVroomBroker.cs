// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;

namespace TerraMap.Providers.Vroom.Brokers.Vrooms
{
    internal interface IVroomBroker
    {
        ValueTask<VroomPlanResponse> PostPlanRequestAsync(
            VroomPlanRequest vroomPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
