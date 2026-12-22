// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Rendering.Raster.Brokers.DateTimes;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.RasterTiles;
using TerraMap.Rendering.Raster.Brokers.Scenes;
using TerraMap.Rendering.Raster.Brokers.Surfaces;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Services.Foundations.RasterTiles;
using TerraMap.Rendering.Raster.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Services.Orchestrations.Maps;

namespace TerraMap.Rendering.Raster
{
    public partial class RasterMapRenderer
    {
        private static ServiceProvider ConfigureDependencies(
            RasterMapRendererConfiguration rasterMapRendererConfiguration)
        {
            var services = new ServiceCollection();
            services.AddSingleton(rasterMapRendererConfiguration);
            services.AddSingleton(rasterMapRendererConfiguration.LoggerFactory ?? NullLoggerFactory.Instance);
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            RegisterBrokers(services);
            RegisterServices(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterBrokers(IServiceCollection services)
        {
            services.AddTransient<IDateTimeBroker, DateTimeBroker>();
            services.AddTransient<IGeometryBroker, GeometryBroker>();
            services.AddTransient<ILoggingBroker, LoggingBroker>();
            services.AddTransient<IRasterTileBroker, RasterTileBroker>();
            services.AddSingleton<ISceneBroker, SceneBroker>();
            services.AddSingleton<ISurfaceBroker, SurfaceBroker>();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IRasterTileService, RasterTileService>();
            services.AddTransient<ISceneService, SceneService>();
            services.AddTransient<ISurfaceService, SurfaceService>();
            services.AddTransient<IMapOrchestrationService, MapOrchestrationService>();
        }
    }
}
