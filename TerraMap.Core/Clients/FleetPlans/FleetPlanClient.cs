// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Services.Foundations.FleetPlans;

namespace TerraMap.Core.Clients.FleetPlans
{
    internal class FleetPlanClient : IFleetPlanClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public FleetPlanClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(fleetPlanService =>
                fleetPlanService.RetrieveFleetPlanAsync(fleetPlanRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IFleetPlanService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IFleetPlanService fleetPlanService =
                serviceScope.ServiceProvider.GetRequiredService<IFleetPlanService>();

            return await returningFunction(fleetPlanService);
        }
    }
}
