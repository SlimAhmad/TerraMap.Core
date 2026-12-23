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
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Providers.Nominatim.Models.Providers.Exceptions;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions;
using TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces;
using Xeptions;

namespace TerraMap.Providers.Nominatim
{
    /// <summary>
    /// Gets places from a Nominatim server that the app chooses.
    /// </summary>
    public sealed class NominatimPlaceProvider : IPlaceProvider, IDisposable
    {
        private readonly NominatimBroker nominatimBroker;
        private readonly INominatimPlaceService nominatimPlaceService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NominatimPlaceProvider"/> class.
        /// </summary>
        /// <param name="nominatimConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="nominatimConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public NominatimPlaceProvider(NominatimConfiguration nominatimConfiguration)
        {
            ArgumentNullException.ThrowIfNull(nominatimConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.ServerUrl);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.UserAgent);

            ILoggerFactory loggerFactory =
                nominatimConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.nominatimBroker = new NominatimBroker(nominatimConfiguration);

            this.nominatimPlaceService = new NominatimPlaceService(
                this.nominatimBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = nominatimConfiguration.Name;
            Capabilities = CreateCapabilities(nominatimConfiguration);
        }

        internal NominatimPlaceProvider(INominatimPlaceService nominatimPlaceService) =>
            this.nominatimPlaceService = nominatimPlaceService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public PlaceCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<Place>> GetPlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.nominatimPlaceService.RetrievePlacesAsync(placeRequest, cancellationToken);
            }
            catch (NominatimPlaceValidationException nominatimPlaceValidationException)
            {
                throw CreateProviderValidationException(
                    nominatimPlaceValidationException.InnerException as Xeption);
            }
            catch (NominatimPlaceDependencyValidationException nominatimPlaceDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    nominatimPlaceDependencyValidationException.InnerException as Xeption);
            }
            catch (NominatimPlaceDependencyException nominatimPlaceDependencyException)
            {
                throw CreateProviderDependencyException(
                    nominatimPlaceDependencyException.InnerException as Xeption);
            }
            catch (NominatimPlaceServiceException nominatimPlaceServiceException)
            {
                throw CreateProviderServiceException(
                    nominatimPlaceServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.nominatimBroker?.Dispose();

        private static PlaceCapabilities CreateCapabilities(NominatimConfiguration nominatimConfiguration)
        {
            return new PlaceCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 40,
                Attribution = nominatimConfiguration.Attribution
            };
        }

        private static NominatimPlaceProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new NominatimPlaceProviderValidationException(
                message: "Nominatim place provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static NominatimPlaceProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new NominatimPlaceProviderDependencyException(
                message: "Nominatim place provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static NominatimPlaceProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new NominatimPlaceProviderServiceException(
                message: "Nominatim place provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
