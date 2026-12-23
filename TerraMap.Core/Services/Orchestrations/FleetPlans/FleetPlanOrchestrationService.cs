// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.FleetPlans;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using TerraMap.Core.Services.Foundations.Routes;

namespace TerraMap.Core.Services.Orchestrations.FleetPlans
{
    internal partial class FleetPlanOrchestrationService : IFleetPlanOrchestrationService
    {
        private readonly IFleetPlanService fleetPlanService;
        private readonly IRouteMatrixService routeMatrixService;
        private readonly IRouteService routeService;
        private readonly ILoggingBroker loggingBroker;

        public FleetPlanOrchestrationService(
            IFleetPlanService fleetPlanService,
            IRouteMatrixService routeMatrixService,
            IRouteService routeService,
            ILoggingBroker loggingBroker)
        {
            this.fleetPlanService = fleetPlanService;
            this.routeMatrixService = routeMatrixService;
            this.routeService = routeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
