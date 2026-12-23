// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    /// <summary>
    /// Runs trips with a Mapbox mobile navigation SDK. The SDK runs one trip at a time, so a new trip
    /// takes the place of the last one.
    /// </summary>
    internal interface IMapboxTripBroker
    {
        /// <summary>
        /// Starts a trip from the current location, and sets its id, date and route response. No trip
        /// starts when the code in the response isn't "Ok".
        /// </summary>
        ValueTask<MapboxTrip> StartTripAsync(
            MapboxTrip mapboxTrip,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Waits for the next progress of a trip. It's null when the trip isn't running.
        /// </summary>
        ValueTask<MapboxTripProgress> GetTripProgressByIdAsync(
            Guid mapboxTripId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stops a trip. It returns null when the trip isn't running.
        /// </summary>
        ValueTask<MapboxTrip> StopTripByIdAsync(
            Guid mapboxTripId,
            CancellationToken cancellationToken = default);
    }
}
