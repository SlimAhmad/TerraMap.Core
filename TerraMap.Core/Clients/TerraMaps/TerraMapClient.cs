// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Core.Brokers.Addresses;
using TerraMap.Core.Brokers.Capabilities;
using TerraMap.Core.Brokers.DateTimes;
using TerraMap.Core.Brokers.GeofencePresences;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.FleetPlans;
using TerraMap.Core.Brokers.Locations;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.MatchedRoutes;
using TerraMap.Core.Brokers.Navigations;
using TerraMap.Core.Brokers.OfflineRegionStorages;
using TerraMap.Core.Brokers.OptimizedRoutes;
using TerraMap.Core.Brokers.Places;
using TerraMap.Core.Brokers.PlaceSuggestions;
using TerraMap.Core.Brokers.RouteMatrices;
using TerraMap.Core.Brokers.Routes;
using TerraMap.Core.Brokers.TileMemoryCaches;
using TerraMap.Core.Brokers.Tiles;
using TerraMap.Core.Brokers.TileStorages;
using TerraMap.Core.Brokers.VehicleLocations;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Clients.GeofenceAlerts;
using TerraMap.Core.Clients.Geofences;
using TerraMap.Core.Clients.FleetPlans;
using TerraMap.Core.Clients.Locations;
using TerraMap.Core.Clients.MatchedRoutes;
using TerraMap.Core.Clients.NavigationSessions;
using TerraMap.Core.Clients.OfflineRegions;
using TerraMap.Core.Clients.OptimizedRoutes;
using TerraMap.Core.Clients.Places;
using TerraMap.Core.Clients.RouteMatrices;
using TerraMap.Core.Clients.Routes;
using TerraMap.Core.Clients.Tiles;
using TerraMap.Core.Clients.VehicleLocations;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Services.Coordinations.NavigationSessions;
using TerraMap.Core.Services.Foundations.Addresses;
using TerraMap.Core.Services.Foundations.Capabilities;
using TerraMap.Core.Services.Foundations.FleetPlans;
using TerraMap.Core.Services.Foundations.GeofencePresences;
using TerraMap.Core.Services.Foundations.Locations;
using TerraMap.Core.Services.Foundations.MatchedRoutes;
using TerraMap.Core.Services.Foundations.NavigationSessions;
using TerraMap.Core.Services.Foundations.OfflineRegions;
using TerraMap.Core.Services.Foundations.OptimizedRoutes;
using TerraMap.Core.Services.Foundations.Places;
using TerraMap.Core.Services.Foundations.PlaceSuggestions;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using TerraMap.Core.Services.Foundations.Routes;
using TerraMap.Core.Services.Foundations.TileMemoryCaches;
using TerraMap.Core.Services.Foundations.Tiles;
using TerraMap.Core.Services.Foundations.TileStorages;
using TerraMap.Core.Services.Foundations.VehicleLocations;
using TerraMap.Core.Services.Orchestrations.FleetPlans;
using TerraMap.Core.Services.Orchestrations.NavigationSessions;
using TerraMap.Core.Services.Orchestrations.OfflineRegions;
using TerraMap.Core.Services.Orchestrations.Places;
using TerraMap.Core.Services.Orchestrations.Tiles;
using TerraMap.Core.Services.Processings.GeofenceAlerts;
using TerraMap.Core.Services.Processings.Geofences;
using TerraMap.Core.Services.Processings.Locations;
using TerraMap.Core.Services.Processings.NavigationSessions;
using TerraMap.Core.Services.Processings.Routes;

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
            RouteClient = this.serviceProvider.GetRequiredService<IRouteClient>();
            OptimizedRouteClient = this.serviceProvider.GetRequiredService<IOptimizedRouteClient>();
            PlaceClient = this.serviceProvider.GetRequiredService<IPlaceClient>();
            RouteMatrixClient = this.serviceProvider.GetRequiredService<IRouteMatrixClient>();
            MatchedRouteClient = this.serviceProvider.GetRequiredService<IMatchedRouteClient>();
            FleetPlanClient = this.serviceProvider.GetRequiredService<IFleetPlanClient>();
            LocationClient = this.serviceProvider.GetRequiredService<ILocationClient>();
            VehicleLocationClient = this.serviceProvider.GetRequiredService<IVehicleLocationClient>();
            GeofenceClient = this.serviceProvider.GetRequiredService<IGeofenceClient>();
            GeofenceAlertClient = this.serviceProvider.GetRequiredService<IGeofenceAlertClient>();
            OfflineRegionClient = this.serviceProvider.GetRequiredService<IOfflineRegionClient>();
            NavigationClient = this.serviceProvider.GetRequiredService<INavigationClient>();
            TileClient = this.serviceProvider.GetRequiredService<ITileClient>();
        }

        /// <inheritdoc />
        public ICapabilityClient CapabilityClient { get; }

        /// <inheritdoc />
        public IRouteClient RouteClient { get; }

        /// <inheritdoc />
        public IOptimizedRouteClient OptimizedRouteClient { get; }

        /// <inheritdoc />
        public IPlaceClient PlaceClient { get; }

        /// <inheritdoc />
        public IRouteMatrixClient RouteMatrixClient { get; }

        /// <inheritdoc />
        public IMatchedRouteClient MatchedRouteClient { get; }

        /// <inheritdoc />
        public IFleetPlanClient FleetPlanClient { get; }

        /// <inheritdoc />
        public ILocationClient LocationClient { get; }

        /// <inheritdoc />
        public IVehicleLocationClient VehicleLocationClient { get; }

        /// <inheritdoc />
        public IGeofenceClient GeofenceClient { get; }

        /// <inheritdoc />
        public IGeofenceAlertClient GeofenceAlertClient { get; }

        /// <inheritdoc />
        public IOfflineRegionClient OfflineRegionClient { get; }

        /// <inheritdoc />
        public INavigationClient NavigationClient { get; }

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
            RegisterStorageBrokers(services, terraMapConfiguration);
            RegisterNavigationBroker(services, terraMapConfiguration);
            RegisterFoundationServices(services);
            RegisterOrchestrationServices(services);
            RegisterProcessingServices(services);
            RegisterCoordinationServices(services);
            RegisterClients(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterConfiguration(
            IServiceCollection services,
            TerraMapConfiguration terraMapConfiguration)
        {
            services.AddSingleton(terraMapConfiguration);
            services.AddSingleton(terraMapConfiguration.LoggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));

            if (terraMapConfiguration.TileProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.TileProvider);
            }

            if (terraMapConfiguration.RouteProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.RouteProvider);
            }

            if (terraMapConfiguration.AddressProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.AddressProvider);
            }

            if (terraMapConfiguration.OptimizedRouteProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.OptimizedRouteProvider);
            }

            if (terraMapConfiguration.PlaceProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.PlaceProvider);
            }

            if (terraMapConfiguration.PlaceSuggestionProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.PlaceSuggestionProvider);
            }

            if (terraMapConfiguration.RouteMatrixProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.RouteMatrixProvider);
            }

            if (terraMapConfiguration.MatchedRouteProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.MatchedRouteProvider);
            }

            if (terraMapConfiguration.FleetPlanProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.FleetPlanProvider);
            }

            if (terraMapConfiguration.LocationProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.LocationProvider);
            }

            if (terraMapConfiguration.VehicleLocationProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.VehicleLocationProvider);
            }

            if (terraMapConfiguration.NavigationProvider is not null)
            {
                services.AddSingleton(terraMapConfiguration.NavigationProvider);
            }
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<IAddressBroker, AddressBroker>();
            services.AddTransient<ICapabilityBroker, CapabilityBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddSingleton<IGeofencePresenceBroker, GeofencePresenceBroker>();
            services.AddTransient<IGeometryBroker, GeometryBroker>();
            services.AddTransient<IFleetPlanBroker, FleetPlanBroker>();
            services.AddTransient<ILocationBroker, LocationBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IMatchedRouteBroker, MatchedRouteBroker>();
            services.AddTransient<IOptimizedRouteBroker, OptimizedRouteBroker>();
            services.AddTransient<IPlaceBroker, PlaceBroker>();
            services.AddTransient<IPlaceSuggestionBroker, PlaceSuggestionBroker>();
            services.AddTransient<IRouteBroker, RouteBroker>();
            services.AddTransient<IRouteMatrixBroker, RouteMatrixBroker>();
            services.AddTransient<ITileBroker, TileBroker>();
            services.AddSingleton<ITileMemoryCacheBroker, TileMemoryCacheBroker>();
            services.AddTransient<IVehicleLocationBroker, VehicleLocationBroker>();
        }

        private static void RegisterStorageBrokers(
            IServiceCollection services,
            TerraMapConfiguration terraMapConfiguration)
        {
            if (terraMapConfiguration.TileProvider is null
                || string.IsNullOrWhiteSpace(terraMapConfiguration.TileStorageFilePath))
            {
                services.AddSingleton<IOfflineRegionStorageBroker, NullOfflineRegionStorageBroker>();
                services.AddSingleton<ITileStorageBroker, NullTileStorageBroker>();
            }
            else
            {
                services.AddSingleton<IOfflineRegionStorageBroker, OfflineRegionStorageBroker>();
                services.AddSingleton<ITileStorageBroker, TileStorageBroker>();
            }
        }

        private static void RegisterNavigationBroker(
            IServiceCollection services,
            TerraMapConfiguration terraMapConfiguration)
        {
            if (terraMapConfiguration.NavigationProvider is null)
            {
                services.AddTransient<INavigationBroker, NullNavigationBroker>();
            }
            else
            {
                services.AddTransient<INavigationBroker, NavigationBroker>();
            }
        }

        private static void RegisterFoundationServices(IServiceCollection services)
        {
            services.AddTransient<IAddressService, AddressService>();
            services.AddTransient<ICapabilityService, CapabilityService>();
            services.AddTransient<IFleetPlanService, FleetPlanService>();
            services.AddTransient<IGeofencePresenceService, GeofencePresenceService>();
            services.AddTransient<ILocationService, LocationService>();
            services.AddTransient<IMatchedRouteService, MatchedRouteService>();
            services.AddTransient<INavigationSessionService, NavigationSessionService>();
            services.AddTransient<IOfflineRegionService, OfflineRegionService>();
            services.AddTransient<IOptimizedRouteService, OptimizedRouteService>();
            services.AddTransient<IPlaceService, PlaceService>();
            services.AddTransient<IPlaceSuggestionService, PlaceSuggestionService>();
            services.AddTransient<IRouteMatrixService, RouteMatrixService>();
            services.AddTransient<IRouteService, RouteService>();
            services.AddTransient<ITileMemoryCacheService, TileMemoryCacheService>();
            services.AddTransient<ITileService, TileService>();
            services.AddTransient<ITileStorageService, TileStorageService>();
            services.AddTransient<IVehicleLocationService, VehicleLocationService>();
        }

        private static void RegisterOrchestrationServices(IServiceCollection services)
        {
            services.AddTransient<INavigationOrchestrationService, NavigationOrchestrationService>();
            services.AddTransient<IOfflineRegionOrchestrationService, OfflineRegionOrchestrationService>();
            services.AddTransient<IFleetPlanOrchestrationService, FleetPlanOrchestrationService>();
            services.AddTransient<IPlaceOrchestrationService, PlaceOrchestrationService>();
            services.AddTransient<ITileOrchestrationService, TileOrchestrationService>();
        }

        private static void RegisterProcessingServices(IServiceCollection services)
        {
            services.AddTransient<IGeofenceAlertProcessingService, GeofenceAlertProcessingService>();
            services.AddTransient<IGeofenceProcessingService, GeofenceProcessingService>();
            services.AddTransient<ILocationProcessingService, LocationProcessingService>();
            services.AddTransient<INavigationSessionProcessingService, NavigationSessionProcessingService>();
            services.AddTransient<IRouteProcessingService, RouteProcessingService>();
        }

        private static void RegisterCoordinationServices(IServiceCollection services) =>
            services.AddTransient<INavigationCoordinationService, NavigationCoordinationService>();

        private static void RegisterClients(IServiceCollection services)
        {
            services.AddSingleton<ICapabilityClient, CapabilityClient>();
            services.AddSingleton<IGeofenceAlertClient, GeofenceAlertClient>();
            services.AddSingleton<IGeofenceClient, GeofenceClient>();
            services.AddSingleton<IFleetPlanClient, FleetPlanClient>();
            services.AddSingleton<ILocationClient, LocationClient>();
            services.AddSingleton<IMatchedRouteClient, MatchedRouteClient>();
            services.AddSingleton<INavigationClient, NavigationClient>();
            services.AddSingleton<IOfflineRegionClient, OfflineRegionClient>();
            services.AddSingleton<IOptimizedRouteClient, OptimizedRouteClient>();
            services.AddSingleton<IPlaceClient, PlaceClient>();
            services.AddSingleton<IRouteClient, RouteClient>();
            services.AddSingleton<IRouteMatrixClient, RouteMatrixClient>();
            services.AddSingleton<ITileClient, TileClient>();
            services.AddSingleton<IVehicleLocationClient, VehicleLocationClient>();
        }
    }
}
