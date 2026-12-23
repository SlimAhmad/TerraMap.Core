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
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Providers.Nominatim.Models.Providers.Exceptions;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;
using TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses;
using Xeptions;

namespace TerraMap.Providers.Nominatim
{
    /// <summary>
    /// Gets addresses from a Nominatim server that the app chooses.
    /// </summary>
    public sealed class NominatimAddressProvider : IAddressProvider, IDisposable
    {
        private readonly NominatimBroker nominatimBroker;
        private readonly INominatimAddressService nominatimAddressService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NominatimAddressProvider"/> class.
        /// </summary>
        /// <param name="nominatimConfiguration">The server and app settings to use.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="nominatimConfiguration"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a required setting is missing.
        /// </exception>
        public NominatimAddressProvider(NominatimConfiguration nominatimConfiguration)
        {
            ArgumentNullException.ThrowIfNull(nominatimConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.ServerUrl);
            ArgumentException.ThrowIfNullOrWhiteSpace(nominatimConfiguration.UserAgent);

            ILoggerFactory loggerFactory =
                nominatimConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.nominatimBroker = new NominatimBroker(nominatimConfiguration);

            this.nominatimAddressService = new NominatimAddressService(
                this.nominatimBroker,
                loggingBroker: new LoggingBroker(loggerFactory.CreateLogger<LoggingBroker>()));

            Name = nominatimConfiguration.Name;
            Capabilities = CreateCapabilities(nominatimConfiguration);
        }

        internal NominatimAddressProvider(INominatimAddressService nominatimAddressService) =>
            this.nominatimAddressService = nominatimAddressService;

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
                return await this.nominatimAddressService.RetrieveAddressesAsync(addressRequest, cancellationToken);
            }
            catch (NominatimAddressValidationException nominatimAddressValidationException)
            {
                throw CreateProviderValidationException(
                    nominatimAddressValidationException.InnerException as Xeption);
            }
            catch (NominatimAddressDependencyValidationException nominatimAddressDependencyValidationException)
            {
                throw CreateProviderValidationException(
                    nominatimAddressDependencyValidationException.InnerException as Xeption);
            }
            catch (NominatimAddressDependencyException nominatimAddressDependencyException)
            {
                throw CreateProviderDependencyException(
                    nominatimAddressDependencyException.InnerException as Xeption);
            }
            catch (NominatimAddressServiceException nominatimAddressServiceException)
            {
                throw CreateProviderServiceException(
                    nominatimAddressServiceException.InnerException as Xeption);
            }
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.nominatimBroker?.Dispose();

        private static AddressCapabilities CreateCapabilities(NominatimConfiguration nominatimConfiguration)
        {
            return new AddressCapabilities
            {
                IsCoordinateSupported = true,
                IsBoundsSupported = true,
                IsCountryCodesSupported = true,
                MaximumResultCount = 40,
                Attribution = nominatimConfiguration.Attribution
            };
        }

        private static NominatimAddressProviderValidationException CreateProviderValidationException(
            Xeption innerException)
        {
            return new NominatimAddressProviderValidationException(
                message: "Nominatim address provider validation error occurred, fix the errors and try again.",
                innerException,
                data: innerException.Data);
        }

        private static NominatimAddressProviderDependencyException CreateProviderDependencyException(
            Xeption innerException)
        {
            return new NominatimAddressProviderDependencyException(
                message: "Nominatim address provider dependency error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }

        private static NominatimAddressProviderServiceException CreateProviderServiceException(
            Xeption innerException)
        {
            return new NominatimAddressProviderServiceException(
                message: "Nominatim address provider service error occurred, contact support.",
                innerException,
                data: innerException.Data);
        }
    }
}
