// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Models.Clients.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Clients.MatchedRoutes
{
    /// <summary>
    /// Defines the client for matching recorded traces to roads.
    /// </summary>
    public interface IMatchedRouteClient
    {
        /// <summary>
        /// Retrieves the roads that a recorded trace most likely followed.
        /// </summary>
        /// <param name="matchedRouteRequest">The recorded trace and how it was travelled.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The parts of the trace on roads, in order. A trace without gaps has one.</returns>
        /// <exception cref="MatchedRouteClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when the trace matches no roads.
        /// </exception>
        /// <exception cref="MatchedRouteClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="MatchedRouteClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
