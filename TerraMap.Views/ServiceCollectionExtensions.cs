// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Views
{
    /// <summary>
    /// Registers TerraMap in the services of an app.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers one <see cref="Core.Clients.TerraMaps.ITerraMapClient"/> for the whole app, and the
        /// view services of the TerraMap components.
        /// </summary>
        /// <param name="services">The services of the app.</param>
        /// <param name="terraMapConfiguration">The providers and settings to use.</param>
        /// <returns>The same services, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static IServiceCollection AddTerraMap(
            this IServiceCollection services,
            TerraMapConfiguration terraMapConfiguration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(terraMapConfiguration);

            return AddTerraMap(services, _ => new TerraMapClient(terraMapConfiguration));
        }

        /// <summary>
        /// Registers TerraMap as the other method does, with settings that are made when the app first
        /// needs them. They already have the logs of the app.
        /// </summary>
        /// <param name="services">The services of the app.</param>
        /// <param name="configureTerraMap">Sets the providers and settings to use.</param>
        /// <returns>The same services, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static IServiceCollection AddTerraMap(
            this IServiceCollection services,
            Action<TerraMapConfiguration> configureTerraMap)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configureTerraMap);

            return AddTerraMap(services, serviceProvider =>
            {
                var terraMapConfiguration = new TerraMapConfiguration();
                terraMapConfiguration.LoggerFactory = serviceProvider.GetService<ILoggerFactory>();
                configureTerraMap(terraMapConfiguration);

                return new TerraMapClient(terraMapConfiguration);
            });
        }

        private static IServiceCollection AddTerraMap(
            IServiceCollection services,
            Func<IServiceProvider, ITerraMapClient> createTerraMapClient)
        {
            services.AddSingleton(createTerraMapClient);

            services.AddTransient<IMapViewService>(serviceProvider =>
                serviceProvider.GetRequiredService<ITerraMapClient>()
                    .CreateMapViewService(serviceProvider.GetService<ILoggerFactory>()));

            return services;
        }
    }
}
