// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Providers.Vroom.Brokers.Loggings;
using TerraMap.Providers.Vroom.Brokers.Vrooms;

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

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
