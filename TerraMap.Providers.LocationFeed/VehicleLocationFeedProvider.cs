// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.LocationFeed.Models.Providers.Exceptions;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;
using TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds;
using Xeptions;

namespace TerraMap.Providers.LocationFeed
{
    /// <summary>
    /// Gives TerraMap the locations of many vehicles that the app adds to it, for example those that
    /// drivers send to the app's server. Only the newest one of each vehicle is kept, in memory.
    /// </summary>
    public sealed class VehicleLocationFeedProvider : IVehicleLocationProvider
    {
        private readonly IVehicleLocationFeedService vehicleLocationFeedService;

        private delegate ValueTask<T> ReturningFunction<T>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleLocationFeedProvider"/> class.
        /// </summary>
        /// <param name="vehicleLocationFeedConfiguration">The settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="vehicleLocationFeedConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the name is missing.
        /// </exception>
        public VehicleLocationFeedProvider(VehicleLocationFeedConfiguration vehicleLocationFeedConfiguration)
        {
            ArgumentNullException.ThrowIfNull(vehicleLocationFeedConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(vehicleLocationFeedConfiguration.Name);

            ILoggerFactory loggerFactory =
                vehicleLocationFeedConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.vehicleLocationFeedService = new VehicleLocationFeedService(
                vehicleLocationFeedBroker: new VehicleLocationFeedBroker(),
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = vehicleLocationFeedConfiguration.Name;

            Capabilities = new LocationCapabilities
            {
                IsHeadingSupported = true,
                IsSpeedSupported = true
            };
        }

        internal VehicleLocationFeedProvider(IVehicleLocationFeedService vehicleLocationFeedService) =>
            this.vehicleLocationFeedService = vehicleLocationFeedService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public LocationCapabilities Capabilities { get; }

        /// <summary>
        /// Tells the feed where vehicles are. Pass only the vehicles that moved. A location that isn't
        /// newer than the last one of the same vehicle is ignored. If one location is invalid, none
        /// is added.
        /// </summary>
        /// <param name="vehicleLocations">Where each vehicle is and when that was recorded.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The newest location of each vehicle that was passed.</returns>
        /// <exception cref="TerraMap.Abstractions.VehicleLocations.Exceptions.IVehicleLocationProviderValidationException">
        /// Thrown when a location is invalid. Its data names the position of each invalid location in
        /// the list.
        /// </exception>
        public ValueTask<List<VehicleLocation>> AddVehicleLocationsAsync(
            List<VehicleLocation> vehicleLocations,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.vehicleLocationFeedService.AddVehicleLocationsAsync(vehicleLocations, cancellationToken));
        }

        /// <summary>
        /// Removes a vehicle, for example when its driver goes offline. It comes back when a newer
        /// location is added.
        /// </summary>
        /// <param name="vehicleId">What the app knows the vehicle by.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The last location of the vehicle, or null if it was never known.</returns>
        /// <exception cref="TerraMap.Abstractions.VehicleLocations.Exceptions.IVehicleLocationProviderValidationException">
        /// Thrown when the id is missing.
        /// </exception>
        public ValueTask<VehicleLocation> RemoveVehicleLocationByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(vehicleId, cancellationToken));
        }

        /// <inheritdoc />
        public ValueTask<VehicleLocationUpdate> GetVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatch(() =>
                this.vehicleLocationFeedService.RetrieveVehicleLocationsAsync(vehicleLocationRequest, cancellationToken));
        }

        private static async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (VehicleLocationFeedValidationException vehicleLocationFeedValidationException)
            {
                throw new VehicleLocationFeedProviderValidationException(
                    message: "Vehicle location feed provider validation error occurred, fix the errors and try again.",
                    innerException: vehicleLocationFeedValidationException.InnerException as Xeption,
                    data: vehicleLocationFeedValidationException.InnerException.Data);
            }
            catch (VehicleLocationFeedDependencyException vehicleLocationFeedDependencyException)
            {
                throw new VehicleLocationFeedProviderDependencyException(
                    message: "Vehicle location feed provider dependency error occurred, contact support.",
                    innerException: vehicleLocationFeedDependencyException.InnerException as Xeption,
                    data: vehicleLocationFeedDependencyException.InnerException.Data);
            }
            catch (VehicleLocationFeedServiceException vehicleLocationFeedServiceException)
            {
                throw new VehicleLocationFeedProviderServiceException(
                    message: "Vehicle location feed provider service error occurred, contact support.",
                    innerException: vehicleLocationFeedServiceException.InnerException as Xeption,
                    data: vehicleLocationFeedServiceException.InnerException.Data);
            }
        }
    }
}
