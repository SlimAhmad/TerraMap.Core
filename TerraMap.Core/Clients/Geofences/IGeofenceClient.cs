// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Geofences.Exceptions;

namespace TerraMap.Core.Clients.Geofences
{
    /// <summary>
    /// Defines the client for geofences.
    /// </summary>
    public interface IGeofenceClient
    {
        /// <summary>
        /// Retrieves the geofences that the device or vehicle is in.
        /// </summary>
        /// <param name="geofences">The geofences to check.</param>
        /// <param name="locationRequest">How new and how accurate the location must be.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The geofences around the location, in the given order.</returns>
        /// <exception cref="GeofenceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when the location isn't known.
        /// </exception>
        /// <exception cref="GeofenceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="GeofenceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Geofence>> RetrieveGeofencesByLocationAsync(
            List<Geofence> geofences,
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the geofences that a coordinate is in.
        /// </summary>
        /// <param name="geofences">The geofences to check.</param>
        /// <param name="coordinate">The coordinate to look at. No location provider is needed.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The geofences around the coordinate, in the given order.</returns>
        /// <exception cref="GeofenceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when the location isn't known.
        /// </exception>
        /// <exception cref="GeofenceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="GeofenceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate,
            CancellationToken cancellationToken = default);
    }
}
