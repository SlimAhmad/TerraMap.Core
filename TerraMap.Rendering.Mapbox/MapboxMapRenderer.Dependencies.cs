// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Rendering.Mapbox.Brokers.Loggings;
using TerraMap.Rendering.Mapbox.Brokers.MapTiles;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Services.Foundations.MapTiles;
using TerraMap.Rendering.Mapbox.Services.Foundations.Scenes;
using TerraMap.Rendering.Mapbox.Services.Orchestrations.Maps;

namespace TerraMap.Rendering.Mapbox
{
    public abstract partial class MapboxMapRenderer
    {
        private static ServiceProvider ConfigureDependencies(
            MapboxConfiguration mapboxConfiguration,
            ILoggerFactory loggerFactory,
            IMapboxBroker mapboxBroker)
        {
            var services = new ServiceCollection();
            services.AddSingleton(mapboxConfiguration);
            services.AddSingleton(mapboxBroker);
            services.AddSingleton(loggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            RegisterBrokers(services);
            RegisterServices(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IMapTileBroker, MapTileBroker>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IMapTileService, MapTileService>();
            services.AddTransient<ISceneService, SceneService>();
            services.AddTransient<IMapOrchestrationService, MapOrchestrationService>();
        }
    }
}
