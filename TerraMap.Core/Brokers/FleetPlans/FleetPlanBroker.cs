// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;

namespace TerraMap.Core.Brokers.FleetPlans
{
    internal class FleetPlanBroker : IFleetPlanBroker
    {
        private readonly IFleetPlanProvider fleetPlanProvider;

        public FleetPlanBroker(IFleetPlanProvider fleetPlanProvider = null) =>
            this.fleetPlanProvider = fleetPlanProvider;

        public async ValueTask<FleetPlanCapabilities> GetFleetPlanCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.fleetPlanProvider?.Capabilities;
        }

        public async ValueTask<FleetPlan> GetFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.fleetPlanProvider.GetFleetPlanAsync(fleetPlanRequest, cancellationToken);
        }
    }
}
