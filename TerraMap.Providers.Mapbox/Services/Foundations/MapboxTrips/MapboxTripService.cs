// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService : IMapboxTripService
    {
        private readonly IMapboxTripBroker mapboxTripBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxTripService(IMapboxTripBroker mapboxTripBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxTripBroker = mapboxTripBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<NavigationSession> StartTripAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationRequestOnStart(navigationRequest);

            MapboxTrip startedTrip =
                await this.mapboxTripBroker.StartTripAsync(
                    MapToMapboxTrip(navigationRequest),
                    cancellationToken);

            ValidateMapboxRouteResponse(startedTrip.RouteResponse);

            return MapToNavigationSession(startedTrip);
        }, cancellationToken);

        public ValueTask<MapboxTripUpdate> RetrieveTripUpdateByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTripId(tripId);

            MapboxTripProgress mapboxTripProgress =
                await this.mapboxTripBroker.GetTripProgressByIdAsync(tripId, cancellationToken);

            ValidateTripIsFound(mapboxTripProgress, tripId);

            return MapToMapboxTripUpdate(tripId, mapboxTripProgress);
        }, cancellationToken);

        public ValueTask<NavigationSession> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTripId(tripId);

            MapboxTrip stoppedTrip =
                await this.mapboxTripBroker.StopTripByIdAsync(tripId, cancellationToken);

            ValidateTripIsFound(stoppedTrip, tripId);

            return MapToNavigationSession(stoppedTrip);
        }, cancellationToken);
    }
}
