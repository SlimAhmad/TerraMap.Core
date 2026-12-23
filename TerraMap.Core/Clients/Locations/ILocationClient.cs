// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Locations.Exceptions;

namespace TerraMap.Core.Clients.Locations
{
    /// <summary>
    /// Defines the client for the location of a device or vehicle.
    /// </summary>
    public interface ILocationClient
    {
        /// <summary>
        /// Retrieves where the device or vehicle is. To follow it, ask again with the time of the
        /// last location in <see cref="LocationRequest.RecordedAfter"/>.
        /// </summary>
        /// <param name="locationRequest">How new and how accurate the location must be.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The location.</returns>
        /// <exception cref="LocationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when the location isn't known.
        /// </exception>
        /// <exception cref="LocationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="LocationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);
    }
}
