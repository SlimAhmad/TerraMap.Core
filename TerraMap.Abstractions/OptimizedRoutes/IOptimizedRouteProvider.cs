// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.OptimizedRoutes
{
    /// <summary>
    /// Defines a source of optimized routes, which visit many stops in an order that saves time.
    /// </summary>
    /// <remarks>
    /// Sources search for the fastest order. For more than a few stops they usually return a good order
    /// that isn't proven to be the fastest one.
    /// <para />
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IOptimizedRouteProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IOptimizedRouteProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IOptimizedRouteProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IOptimizedRouteProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        OptimizedRouteCapabilities Capabilities { get; }

        /// <summary>
        /// Gets a fast order for the stops, and the route through them, from the source.
        /// </summary>
        /// <param name="optimizedRouteRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The order of the stops and the route, or null if the source finds no route.</returns>
        /// <exception cref="Exceptions.IOptimizedRouteProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IOptimizedRouteProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IOptimizedRouteProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<OptimizedRoute> GetOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
