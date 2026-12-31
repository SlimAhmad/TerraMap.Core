// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Configurations;

namespace TerraMap.Providers.Mapbox
{
    /// <summary>
    /// Sets up Mapbox as the provider of TerraMap in one line.
    /// </summary>
    public static class TerraMapConfigurationExtensions
    {
        /// <summary>
        /// Uses Mapbox for raster tiles, routes, stop orders, travel times, matched traces, addresses and
        /// places. Only for desktop, web and servers: in mobile apps, Mapbox's terms require its phone SDKs.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="accessToken">The access token of your Mapbox account.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseMapbox(
            this TerraMapConfiguration terraMapConfiguration,
            string accessToken)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Uses Mapbox with other settings, such as another style. Only for desktop, web and servers: in
        /// mobile apps, Mapbox's terms require its phone SDKs.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="mapboxConfiguration">The access token and other settings.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseMapbox(
            this TerraMapConfiguration terraMapConfiguration,
            MapboxConfiguration mapboxConfiguration)
        {
            throw new NotImplementedException();
        }
    }
}
