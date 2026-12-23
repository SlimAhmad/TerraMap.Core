// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.DateTimes;
using TerraMap.Navigation.Brokers.Geometries;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService : ITripProcessingService
    {
        private readonly ITripService tripService;
        private readonly IGeometryBroker geometryBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public TripProcessingService(
            ITripService tripService,
            IGeometryBroker geometryBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.tripService = tripService;
            this.geometryBroker = geometryBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTripRoute(trip?.Route);

            trip.Id = Guid.NewGuid();
            trip.StartedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            await ResetProgressAsync(trip, NavigationStatus.OnRoute);

            return await this.tripService.AddTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> AdvanceTripAsync(
            Guid tripId,
            Location location,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Trip trip = await this.tripService.RetrieveTripByIdAsync(tripId, cancellationToken);

            double allowedDistanceInMeters =
                Math.Max(trip.Settings.MaximumRouteDistanceInMeters, location.AccuracyInMeters ?? 0);

            RoutePosition routePosition =
                await GetRoutePositionAsync(trip, location.Coordinate, allowedDistanceInMeters);

            trip.Location = location;
            trip.VoiceInstruction = null;

            if (routePosition?.DistanceFromRouteInMeters <= allowedDistanceInMeters)
            {
                await FollowRouteAsync(trip, routePosition);
            }
            else
            {
                MarkOffRoute(trip);
            }

            return await this.tripService.ModifyTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> RerouteTripAsync(
            Trip trip,
            Route route,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTripRoute(route);
            trip.Route = route;
            await ResetProgressAsync(trip, NavigationStatus.Rerouted);

            return await this.tripService.ModifyTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> RetrieveTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.tripService.RetrieveTripByIdAsync(tripId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.tripService.RemoveTripByIdAsync(tripId, cancellationToken);
        }, cancellationToken);

        private async ValueTask FollowRouteAsync(Trip trip, RoutePosition routePosition)
        {
            (_, int nextStepIndex) = await MoveAlongRouteAsync(
                trip,
                routePosition.Coordinate,
                routePosition.DistanceFromStartInMeters);

            trip.OffRouteLocationCount = 0;

            trip.Status = trip.RemainingDistanceInMeters <= trip.Settings.ArrivalDistanceInMeters
                ? NavigationStatus.Arrived
                : NavigationStatus.OnRoute;

            AnnounceNextStep(trip, nextStepIndex);
        }
    }
}
