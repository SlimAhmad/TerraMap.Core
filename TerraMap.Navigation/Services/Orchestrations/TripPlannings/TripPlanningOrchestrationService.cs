// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Processings.Routes;
using TerraMap.Navigation.Services.Processings.Trips;

namespace TerraMap.Navigation.Services.Orchestrations.TripPlannings
{
    internal partial class TripPlanningOrchestrationService : ITripPlanningOrchestrationService
    {
        private readonly IRouteProcessingService routeProcessingService;
        private readonly ITripProcessingService tripProcessingService;
        private readonly ILoggingBroker loggingBroker;

        public TripPlanningOrchestrationService(
            IRouteProcessingService routeProcessingService,
            ITripProcessingService tripProcessingService,
            ILoggingBroker loggingBroker)
        {
            this.routeProcessingService = routeProcessingService;
            this.tripProcessingService = tripProcessingService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            trip.Route = trip.Request.Route
                ?? await RetrieveRouteAsync(trip, trip.Request.Waypoints, cancellationToken);

            return await this.tripProcessingService.StartTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> RerouteTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Route route =
                await RetrieveRouteAsync(trip, GetRemainingWaypoints(trip), cancellationToken);

            return await this.tripProcessingService.RerouteTripAsync(trip, route, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.tripProcessingService.StopTripByIdAsync(tripId, cancellationToken);
        }, cancellationToken);

        private async ValueTask<Route> RetrieveRouteAsync(
            Trip trip,
            IEnumerable<Coordinate> waypoints,
            CancellationToken cancellationToken)
        {
            var routeRequest = new RouteRequest
            {
                Waypoints = [trip.Location.Coordinate, .. waypoints],
                Profile = trip.Request.Profile,
                Vehicle = trip.Request.Vehicle,
                Language = trip.Request.Language
            };

            return await this.routeProcessingService.RetrieveFastestRouteAsync(
                routeRequest,
                cancellationToken);
        }

        // Each leg of a route ends at a waypoint, so the waypoints of finished legs are behind.
        private static IEnumerable<Coordinate> GetRemainingWaypoints(Trip trip)
        {
            double routeLengthInMeters =
                trip.TravelledDistanceInMeters + trip.RemainingDistanceInMeters;

            List<RouteLeg> legs = trip.Route.Legs ?? [];
            double legsLengthInMeters = legs.Sum(leg => leg.DistanceInMeters);
            double scale = legsLengthInMeters > 0 ? routeLengthInMeters / legsLengthInMeters : 0;
            double legEndInMeters = 0;

            int finishedLegCount = legs.TakeWhile(leg =>
            {
                legEndInMeters += leg.DistanceInMeters * scale;

                return legEndInMeters <= trip.TravelledDistanceInMeters;
            }).Count();

            return trip.Request.Waypoints.TakeLast(Math.Max(1, legs.Count - finishedLegCount));
        }
    }
}
