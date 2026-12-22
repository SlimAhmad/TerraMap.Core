// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Brokers.MapTiles;
using TerraMap.Rendering.MapLibre.Brokers.Surfaces;
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles;
using TerraMap.Rendering.MapLibre.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces;
using TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps;

namespace TerraMap.Rendering.MapLibre
{
    public partial class MapLibreMapRenderer
    {
        private static ServiceProvider ConfigureDependencies(
            MapLibreMapRendererConfiguration mapLibreMapRendererConfiguration)
        {
            var services = new ServiceCollection();
            services.AddSingleton(mapLibreMapRendererConfiguration);
            services.AddSingleton(mapLibreMapRendererConfiguration.LoggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            RegisterBrokers(services);
            RegisterServices(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IMapTileBroker, MapTileBroker>();
            services.AddSingleton<IMapLibreBroker, MapLibreBroker>();
            services.AddSingleton<ISurfaceBroker, SurfaceBroker>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IMapTileService, MapTileService>();
            services.AddTransient<ISceneService, SceneService>();
            services.AddTransient<ISurfaceService, SurfaceService>();
            services.AddTransient<IMapOrchestrationService, MapOrchestrationService>();
        }
    }
}
