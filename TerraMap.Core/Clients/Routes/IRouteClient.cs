// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.Routes.Exceptions;

namespace TerraMap.Core.Clients.Routes
{
    /// <summary>
    /// Defines the client for routes.
    /// </summary>
    public interface IRouteClient
    {
        /// <summary>
        /// Retrieves the routes through the waypoints of a request.
        /// </summary>
        /// <param name="routeRequest">What to ask the route provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The routes, best first.</returns>
        /// <exception cref="RouteClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when there is no route.
        /// </exception>
        /// <exception cref="RouteClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="RouteClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the route that takes the least time.
        /// </summary>
        /// <param name="routeRequest">What to ask the route provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The fastest route.</returns>
        /// <exception cref="RouteClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when there is no route.
        /// </exception>
        /// <exception cref="RouteClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="RouteClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<Route> RetrieveFastestRouteAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default);
    }
}
