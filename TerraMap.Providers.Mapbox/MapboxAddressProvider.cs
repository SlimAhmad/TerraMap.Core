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
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses;
using Xeptions;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets addresses from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxAddressProvider : IAddressProvider, IDisposable
    {
        private readonly IDisposable mapboxBroker;
        private readonly IMapboxAddressService mapboxAddressService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxAddressProvider"/> class.
        /// </summary>
        /// <param name="mapboxConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mapboxConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public MapboxAddressProvider(MapboxConfiguration mapboxConfiguration)
            : this(mapboxConfiguration, CreateMapboxBroker(mapboxConfiguration))
        { }

        internal MapboxAddressProvider(MapboxConfiguration mapboxConfiguration, IMapboxBroker mapboxBroker)
        {
            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = mapboxBroker as IDisposable;

            this.mapboxAddressService = new MapboxAddressService(
                mapboxBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = "Mapbox";
            Capabilities = CreateCapabilities(mapboxConfiguration);
        }

        internal MapboxAddressProvider(IMapboxAddressService mapboxAddressService) =>
            this.mapboxAddressService = mapboxAddressService;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public AddressCapabilities Capabilities { get; }

        /// <inheritdoc />
        public async ValueTask<List<Address>> GetAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await this.mapboxAddressService.RetrieveAddressesAsync(addressRequest, cancellationToken);
            }
            catch (MapboxAddressValidationException mapboxAddressValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxAddressValidationException.InnerException as Xeption);
            }
            catch (MapboxAddressDependencyValidationException mapboxAddressDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    mapboxAddressDependencyValidationException.InnerException as Xeption);
            }
            catch (MapboxAddressDependencyException mapboxAddressDependencyException)
            {
                throw CreateProviderDependencyException(
                    mapboxAddressDependencyException.InnerException as Xeption);
            }
            catch (MapboxAddressServiceException mapboxAddressServiceException)
            {
                throw CreateProviderServiceException(
                    mapboxAddressServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

        private static MapboxBroker CreateMapboxBroker(MapboxConfiguration mapboxConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            return new MapboxBroker(mapboxConfiguration);
        }

        private static AddressCapabilities CreateCapabilities(MapboxConfiguration mapboxConfiguration)
        {
            return new AddressCapabilities
            {
                IsCoordinateSupported = true,
                IsBoundsSupported = true,
                IsCountryCodesSupported = true,
                MaximumResultCount = 10,
                Attribution = mapboxConfiguration.Attribution
            };
        }

        private static MapboxAddressProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new MapboxAddressProviderValidationException(
                message: "Mapbox address provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxAddressProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new MapboxAddressProviderDependencyException(
                message: "Mapbox address provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static MapboxAddressProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new MapboxAddressProviderServiceException(
                message: "Mapbox address provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
