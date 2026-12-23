// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;

namespace TerraMap.Core.Clients.RouteMatrices
{
    /// <summary>
    /// Defines the client for route matrices.
    /// </summary>
    public interface IRouteMatrixClient
    {
        /// <summary>
        /// Retrieves how long it takes to go from each origin to each destination.
        /// </summary>
        /// <param name="routeMatrixRequest">The origins, the destinations and how to travel.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The matrix. A cell without a duration has no way between its coordinates.</returns>
        /// <exception cref="RouteMatrixClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="RouteMatrixClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="RouteMatrixClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default);
    }
}
