// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Brokers.WebMaps;
using TerraMap.Blazor.Brokers.MapTiles;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Blazor.Services.Foundations.MapTiles;
using TerraMap.Blazor.Services.Foundations.Scenes;
using TerraMap.Blazor.Services.Orchestrations.Maps;

namespace TerraMap.Blazor
{
    public abstract partial class WebMapRenderer
    {
        private static ServiceProvider ConfigureDependencies(
            WebMapConfiguration webMapConfiguration,
            ILoggerFactory loggerFactory,
            IJSRuntime jsRuntime)
        {
            var services = new ServiceCollection();
            services.AddSingleton(webMapConfiguration);
            services.AddSingleton(jsRuntime);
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
            services.AddSingleton<IWebMapBroker, WebMapBroker>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IMapTileService, MapTileService>();
            services.AddTransient<ISceneService, SceneService>();
            services.AddTransient<IMapOrchestrationService, MapOrchestrationService>();
        }
    }
}
