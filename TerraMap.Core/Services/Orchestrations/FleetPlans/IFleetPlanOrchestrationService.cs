// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;

namespace TerraMap.Core.Services.Orchestrations.FleetPlans
{
    internal interface IFleetPlanOrchestrationService
    {
        ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
