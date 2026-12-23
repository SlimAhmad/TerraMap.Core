// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using TerraMap.Navigation.Services.Orchestrations.TripGuidances;
using TerraMap.Navigation.Services.Orchestrations.TripPlannings;

namespace TerraMap.Navigation.Services.Coordinations.Trips
{
    internal partial class TripCoordinationService : ITripCoordinationService
    {
        private readonly ITripGuidanceOrchestrationService tripGuidanceOrchestrationService;
        private readonly ITripPlanningOrchestrationService tripPlanningOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public TripCoordinationService(
            ITripGuidanceOrchestrationService tripGuidanceOrchestrationService,
            ITripPlanningOrchestrationService tripPlanningOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.tripGuidanceOrchestrationService = tripGuidanceOrchestrationService;
            this.tripPlanningOrchestrationService = tripPlanningOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Trip> StartTripAsync(
            Trip trip,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            trip.Location = await this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                new LocationRequest(),
                cancellationToken);

            return await this.tripPlanningOrchestrationService.StartTripAsync(trip, cancellationToken);
        }, cancellationToken);

        public ValueTask<Trip> AdvanceTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Trip trip =
                await this.tripGuidanceOrchestrationService.GuideTripByIdAsync(tripId, cancellationToken);

            return trip.Status is NavigationStatus.OffRoute
                ? await RerouteTripAsync(trip, cancellationToken)
                : trip;
        }, cancellationToken);

        public ValueTask<Trip> StopTripByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.tripPlanningOrchestrationService.StopTripByIdAsync(tripId, cancellationToken);
        }, cancellationToken);

        // Without a new route the trip stays off its route, and the next location tries again.
        private async ValueTask<Trip> RerouteTripAsync(Trip trip, CancellationToken cancellationToken)
        {
            try
            {
                return await this.tripPlanningOrchestrationService.RerouteTripAsync(
                    trip,
                    cancellationToken);
            }
            catch (Exception exception)
                when (exception is TripPlanningOrchestrationDependencyValidationException
                    or TripPlanningOrchestrationDependencyException
                    or TripPlanningOrchestrationServiceException)
            {
                return trip;
            }
        }
    }
}
