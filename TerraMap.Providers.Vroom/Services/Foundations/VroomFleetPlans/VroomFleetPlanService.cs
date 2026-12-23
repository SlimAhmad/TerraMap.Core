// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Brokers.Loggings;
using TerraMap.Providers.Vroom.Brokers.Vrooms;
using TerraMap.Providers.Vroom.Models.Brokers.Vrooms;

namespace TerraMap.Providers.Vroom.Services.Foundations.VroomFleetPlans
{
    internal partial class VroomFleetPlanService : IVroomFleetPlanService
    {
        private readonly IVroomBroker vroomBroker;
        private readonly ILoggingBroker loggingBroker;

        public VroomFleetPlanService(IVroomBroker vroomBroker, ILoggingBroker loggingBroker)
        {
            this.vroomBroker = vroomBroker;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            VroomPlanResponse vroomPlanResponse =
                await this.vroomBroker.PostPlanRequestAsync(
                    MapToVroomPlanRequest(fleetPlanRequest),
                    cancellationToken);

            return MapToFleetPlan(vroomPlanResponse, fleetPlanRequest);
        }
    }
}
