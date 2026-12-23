// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Brokers.DateTimes;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Brokers.MarkerMovements;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Services.Foundations.MarkerCameras;
using TerraMap.Markers.Services.Foundations.MarkerLayers;
using TerraMap.Markers.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Services.Orchestrations.Markers;

namespace TerraMap.Markers.Clients.Markers
{
    public partial class MarkerClient
    {
        private static ServiceProvider ConfigureDependencies(
            IMapRenderer mapRenderer,
            MarkerConfiguration markerConfiguration)
        {
            var services = new ServiceCollection();
            services.AddSingleton(mapRenderer);
            services.AddSingleton(markerConfiguration);
            services.AddSingleton(markerConfiguration.LoggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            RegisterBrokers(services);
            RegisterServices(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<IGeometryBroker, GeometryBroker>();
            services.AddSingleton<IMarkerMovementBroker, MarkerMovementBroker>();
            services.AddSingleton<IMapBroker, MapBroker>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IMarkerMovementService, MarkerMovementService>();
            services.AddTransient<IMarkerLayerService, MarkerLayerService>();
            services.AddTransient<IMarkerCameraService, MarkerCameraService>();
            services.AddTransient<IMarkerOrchestrationService, MarkerOrchestrationService>();
        }
    }
}
