// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.FleetPlans;

namespace TerraMap.Core.Services.Foundations.FleetPlans
{
    internal partial class FleetPlanService : IFleetPlanService
    {
        private readonly IFleetPlanBroker fleetPlanBroker;
        private readonly ILoggingBroker loggingBroker;

        public FleetPlanService(IFleetPlanBroker fleetPlanBroker, ILoggingBroker loggingBroker)
        {
            this.fleetPlanBroker = fleetPlanBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFleetPlanRequestOnRetrieve(fleetPlanRequest);

            FleetPlanCapabilities fleetPlanCapabilities =
                await this.fleetPlanBroker.GetFleetPlanCapabilitiesAsync(cancellationToken);

            ValidateFleetPlanRequestIsSupported(fleetPlanRequest, fleetPlanCapabilities);

            FleetPlan fleetPlan =
                await this.fleetPlanBroker.GetFleetPlanAsync(fleetPlanRequest, cancellationToken);

            return fleetPlan;
        }, cancellationToken);
    }
}
