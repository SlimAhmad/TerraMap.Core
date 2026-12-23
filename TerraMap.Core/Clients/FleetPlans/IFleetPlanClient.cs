// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Core.Models.Clients.FleetPlans.Exceptions;

namespace TerraMap.Core.Clients.FleetPlans
{
    /// <summary>
    /// Defines the client for fleet plans.
    /// </summary>
    public interface IFleetPlanClient
    {
        /// <summary>
        /// Retrieves a plan of which vehicle does which jobs, and in what order.
        /// </summary>
        /// <param name="fleetPlanRequest">The vehicles and the jobs.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The routes of the vehicles, and the jobs that no vehicle can do in time.</returns>
        /// <exception cref="FleetPlanClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected.
        /// </exception>
        /// <exception cref="FleetPlanClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="FleetPlanClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<FleetPlan> RetrieveFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
