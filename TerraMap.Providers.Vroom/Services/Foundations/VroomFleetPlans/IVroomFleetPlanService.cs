// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal interface IVroomFleetPlanService
    {
        ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
