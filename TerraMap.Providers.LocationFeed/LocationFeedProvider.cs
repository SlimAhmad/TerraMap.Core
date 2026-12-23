// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds;

namespace TerraMap.Providers.LocationFeed
{
    /// <summary>
    /// Gives TerraMap the locations that the app adds to it, for example from a GPS receiver, a
    /// phone's location service or a vehicle's tracker. Only the newest one is kept, in memory.
    /// </summary>
    public sealed class LocationFeedProvider : ILocationProvider
    {
        private readonly ILocationFeedService locationFeedService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocationFeedProvider"/> class.
        /// </summary>
        /// <param name="locationFeedConfiguration">The settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="locationFeedConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the name is missing.
        /// </exception>
        public LocationFeedProvider(LocationFeedConfiguration locationFeedConfiguration)
        {
            ArgumentNullException.ThrowIfNull(locationFeedConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(locationFeedConfiguration.Name);

            ILoggerFactory loggerFactory =
                locationFeedConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.locationFeedService = new LocationFeedService(
                locationFeedBroker: new LocationFeedBroker(),
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = locationFeedConfiguration.Name;

            Capabilities = new LocationCapabilities
            {
                IsHeadingSupported = true,
                IsSpeedSupported = true
            };
        }

        internal LocationFeedProvider(ILocationFeedService locationFeedService) =>
            this.locationFeedService = locationFeedService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public LocationCapabilities Capabilities { get; }

        /// <summary>
        /// Tells the feed where the device or vehicle is. A location that isn't newer than the last
        /// one is ignored.
        /// </summary>
        /// <param name="location">Where it is and when that was recorded.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The newest location of the feed.</returns>
        /// <exception cref="TerraMap.Abstractions.Locations.Exceptions.ILocationProviderValidationException">
        /// Thrown when the location is invalid.
        /// </exception>
        public async ValueTask<Location> AddLocationAsync(
            Location location,
            CancellationToken cancellationToken = default)
        {
            return await this.locationFeedService.AddLocationAsync(location, cancellationToken);
        }

        /// <inheritdoc />
        public async ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.locationFeedService.RetrieveLocationAsync(locationRequest, cancellationToken);
        }
    }
}
