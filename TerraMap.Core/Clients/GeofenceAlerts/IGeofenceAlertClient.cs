// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Models.Clients.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Clients.GeofenceAlerts
{
    /// <summary>
    /// Defines the client that tells when vehicles enter and leave geofences. It remembers in memory
    /// which geofences each vehicle was in, so it works while the app runs and starts anew after a
    /// restart.
    /// </summary>
    public interface IGeofenceAlertClient
    {
        /// <summary>
        /// Compares the new locations of vehicles with the geofences they were in before. Each alert is
        /// returned once, so ask from one place in the app and pass the alerts on from there.
        /// </summary>
        /// <param name="geofenceAlertRequest">The geofences to watch and the new locations.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the operation before it starts.
        /// </param>
        /// <returns>
        /// The alerts that the locations caused, oldest location first. A vehicle that is seen for the
        /// first time in a geofence has entered it.
        /// </returns>
        /// <exception cref="GeofenceAlertClientValidationException">
        /// Thrown when the request is invalid.
        /// </exception>
        /// <exception cref="GeofenceAlertClientDependencyException">
        /// Thrown when the geofences of a vehicle can't be read or stored.
        /// </exception>
        /// <exception cref="GeofenceAlertClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Forgets a vehicle, for example when its driver goes offline. It causes no alert. If a location
        /// of the vehicle comes in later, the vehicle counts as seen for the first time.
        /// </summary>
        /// <param name="vehicleId">What the app knows the vehicle by.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The ids of the geofences that the vehicle was in.</returns>
        /// <exception cref="GeofenceAlertClientValidationException">
        /// Thrown when the id is invalid.
        /// </exception>
        /// <exception cref="GeofenceAlertClientDependencyException">
        /// Thrown when the geofences of a vehicle can't be read or stored.
        /// </exception>
        /// <exception cref="GeofenceAlertClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);
    }
}
