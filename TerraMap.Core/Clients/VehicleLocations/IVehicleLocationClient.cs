// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Clients.VehicleLocations.Exceptions;

namespace TerraMap.Core.Clients.VehicleLocations
{
    /// <summary>
    /// Defines the client for the locations of many vehicles.
    /// </summary>
    public interface IVehicleLocationClient
    {
        /// <summary>
        /// Retrieves where the vehicles are. To follow them, ask again with the version of the last
        /// update in <see cref="VehicleLocationRequest.ChangedAfterVersion"/>. The call then waits
        /// until a vehicle has changed, and returns only the vehicles that did.
        /// </summary>
        /// <param name="vehicleLocationRequest">The version after which vehicles must have changed, or none.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The vehicles that changed, and the version to ask with next.</returns>
        /// <exception cref="VehicleLocationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected.
        /// </exception>
        /// <exception cref="VehicleLocationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="VehicleLocationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default);
    }
}
