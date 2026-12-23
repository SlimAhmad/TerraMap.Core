// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Models.Clients.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Clients.OptimizedRoutes
{
    /// <summary>
    /// Defines the client for optimized routes.
    /// </summary>
    public interface IOptimizedRouteClient
    {
        /// <summary>
        /// Retrieves a fast order to visit stops in, and the route through them.
        /// </summary>
        /// <param name="optimizedRouteRequest">The stops and how to travel.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The order of the stops and the route.</returns>
        /// <exception cref="OptimizedRouteClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="OptimizedRouteClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="OptimizedRouteClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
