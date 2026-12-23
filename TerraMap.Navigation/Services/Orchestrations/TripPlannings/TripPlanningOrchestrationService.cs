// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        private async ValueTask<Route> RetrieveRouteAsync(
            Trip trip,
            IEnumerable<Coordinate> waypoints,
            CancellationToken cancellationToken)
        {
            var routeRequest = new RouteRequest
            {
                Waypoints = [trip.Location.Coordinate, .. waypoints],
                Profile = trip.Request.Profile,
                Language = trip.Request.Language
            };

            return await this.routeProcessingService.RetrieveFastestRouteAsync(
                routeRequest,
                cancellationToken);
        }
    }
}
