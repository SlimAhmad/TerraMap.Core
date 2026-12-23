// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;

namespace TerraMap.Core.Brokers.FleetPlans
{
    internal interface IFleetPlanBroker
    {
        ValueTask<FleetPlanCapabilities> GetFleetPlanCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<FleetPlan> GetFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
