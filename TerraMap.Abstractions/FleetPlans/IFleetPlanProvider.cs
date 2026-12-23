// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.FleetPlans
{
    /// <summary>
    /// Defines a source of fleet plans, which share out jobs between vehicles.
    /// </summary>
    /// <remarks>
    /// Sources search for the cheapest plan. They usually return a good plan that isn't proven to be the
    /// cheapest one.
    /// <para />
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IFleetPlanProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IFleetPlanProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IFleetPlanProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IFleetPlanProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        FleetPlanCapabilities Capabilities { get; }

        /// <summary>
        /// Gets a plan of which vehicle does which jobs, in what order, from the source.
        /// </summary>
        /// <param name="fleetPlanRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The routes of the vehicles, and the jobs that don't fit in any of them.</returns>
        /// <exception cref="Exceptions.IFleetPlanProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IFleetPlanProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IFleetPlanProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<FleetPlan> GetFleetPlanAsync(
            FleetPlanRequest fleetPlanRequest,
            CancellationToken cancellationToken = default);
    }
}
