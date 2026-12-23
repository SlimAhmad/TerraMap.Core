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
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Gets addresses from Mapbox. Use it in desktop apps, on the web and on servers: in mobile apps,
    /// Mapbox's terms only allow its mobile SDKs. The terms also forbid storing the results.
    /// </summary>
    public sealed class MapboxAddressProvider : IAddressProvider, IDisposable
    {
        private readonly MapboxBroker mapboxBroker;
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
        {
            ArgumentNullException.ThrowIfNull(mapboxConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.AccessToken);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxConfiguration.BaseUrl);
            AccessTokenRules.ThrowIfSecret(mapboxConfiguration.AccessToken);

            ILoggerFactory loggerFactory =
                mapboxConfiguration.LoggerFactory ?? NullLoggerFactory.Instance;

            this.mapboxBroker = new MapboxBroker(mapboxConfiguration);

            this.mapboxAddressService = new MapboxAddressService(
                this.mapboxBroker,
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
            return await this.mapboxAddressService.RetrieveAddressesAsync(addressRequest, cancellationToken);
        }

        /// <summary>
        /// Closes the connections to the server.
        /// </summary>
        public void Dispose() =>
            this.mapboxBroker?.Dispose();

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
    }
}
