// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Core.Brokers.Capabilities;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Tiles;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Clients.Tiles;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Services.Foundations.Capabilities;
using TerraMap.Core.Services.Foundations.Tiles;

namespace TerraMap.Core.Clients.TerraMaps
{
    /// <summary>
    /// Represents the entry point to TerraMap. Each client owns its services, so an app can
    /// use several clients with different providers at the same time.
    /// </summary>
    public class TerraMapClient : ITerraMapClient
    {
        private readonly ServiceProvider serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="TerraMapClient"/> class.
        /// </summary>
        /// <param name="terraMapConfiguration">
        /// The providers and settings to use. The app keeps ownership of the providers, so
        /// disposing the client doesn't dispose them.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="terraMapConfiguration"/> is null.
        /// </exception>
        public TerraMapClient(TerraMapConfiguration terraMapConfiguration)
        {
            ArgumentNullException.ThrowIfNull(terraMapConfiguration);
            this.serviceProvider = ConfigureDependencies(terraMapConfiguration);
            CapabilityClient = this.serviceProvider.GetRequiredService<ICapabilityClient>();
            TileClient = this.serviceProvider.GetRequiredService<ITileClient>();
        }

        /// <inheritdoc />
        public ICapabilityClient CapabilityClient { get; }

        /// <inheritdoc />
        public ITileClient TileClient { get; }

        /// <summary>
        /// Releases the services that the client owns.
        /// </summary>
        /// <returns>A task that represents the asynchronous dispose operation.</returns>
        public ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);

            return this.serviceProvider.DisposeAsync();
        }

        private static ServiceProvider ConfigureDependencies(TerraMapConfiguration terraMapConfiguration)
        {
            var services = new ServiceCollection();
            RegisterConfiguration(services, terraMapConfiguration);
            RegisterBrokers(services);
            RegisterFoundationServices(services);
            RegisterClients(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterConfiguration(
            IServiceCollection services,
            TerraMapConfiguration terraMapConfiguration)
        {
            services.AddSingleton(terraMapConfiguration.LoggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

            if (terraMapConfiguration.TileProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.TileProvider);
            }
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<ICapabilityBroker, CapabilityBroker>();
            services.AddTransient<IGeometryBroker, GeometryBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<ITileBroker, TileBroker>();
        }

        private static void RegisterFoundationServices(IServiceCollection services)
        {
            services.AddTransient<ICapabilityService, CapabilityService>();
            services.AddTransient<ITileService, TileService>();
        }

        private static void RegisterClients(IServiceCollection services)
        {
            services.AddSingleton<ICapabilityClient, CapabilityClient>();
            services.AddSingleton<ITileClient, TileClient>();
        }
    }
}
