// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Services.Foundations.Locations;

namespace TerraMap.Navigation.Services.Processings.Locations
{
    internal partial class LocationProcessingService : ILocationProcessingService
    {
        private readonly ILocationService locationService;
        private readonly ILoggingBroker loggingBroker;

        public LocationProcessingService(ILocationService locationService, ILoggingBroker loggingBroker)
        {
            this.locationService = locationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Location location =
                await this.locationService.RetrieveLocationAsync(locationRequest, cancellationToken);

            while (location.AccuracyInMeters > locationRequest.MaximumErrorInMeters)
            {
                var nextLocationRequest = new LocationRequest
                {
                    RecordedAfter = location.RecordedAt,
                    MaximumErrorInMeters = locationRequest.MaximumErrorInMeters
                };

                location =
                    await this.locationService.RetrieveLocationAsync(nextLocationRequest, cancellationToken);
            }

            return location;
        }, cancellationToken);
    }
}
