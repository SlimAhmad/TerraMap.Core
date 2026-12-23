// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Brokers.Locations;
using TerraMap.Navigation.Brokers.Loggings;

namespace TerraMap.Navigation.Services.Foundations.Locations
{
    internal partial class LocationService : ILocationService
    {
        private readonly ILocationBroker locationBroker;
        private readonly ILoggingBroker loggingBroker;

        public LocationService(ILocationBroker locationBroker, ILoggingBroker loggingBroker)
        {
            this.locationBroker = locationBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateLocationRequestOnRetrieve(locationRequest);

            LocationCapabilities locationCapabilities =
                await this.locationBroker.GetLocationCapabilitiesAsync(cancellationToken);

            ValidateLocationRequestIsSupported(locationRequest, locationCapabilities);

            Location location =
                await this.locationBroker.GetLocationAsync(locationRequest, cancellationToken);

            ValidateLocationExists(location);

            return location;
        }, cancellationToken);
    }
}
