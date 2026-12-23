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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
