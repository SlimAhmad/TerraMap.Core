// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Android
{
    /// <summary>
    /// Sets up Mapbox's phone SDKs as the providers of TerraMap in one line.
    /// </summary>
    public static class TerraMapConfigurationExtensions
    {
        /// <summary>
        /// Uses Mapbox's phone SDKs for routes, addresses, places, suggestions, matched traces and
        /// turn-by-turn navigation.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="mapboxAndroidProviders">The providers. The app keeps ownership of them.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseMapboxAndroid(
            this TerraMapConfiguration terraMapConfiguration,
            MapboxAndroidProviders mapboxAndroidProviders)
        {
            ArgumentNullException.ThrowIfNull(terraMapConfiguration);
            ArgumentNullException.ThrowIfNull(mapboxAndroidProviders);
            terraMapConfiguration.RouteProvider = mapboxAndroidProviders.RouteProvider;
            terraMapConfiguration.AddressProvider = mapboxAndroidProviders.AddressProvider;
            terraMapConfiguration.PlaceProvider = mapboxAndroidProviders.PlaceProvider;
            terraMapConfiguration.PlaceSuggestionProvider = mapboxAndroidProviders.PlaceSuggestionProvider;
            terraMapConfiguration.MatchedRouteProvider = mapboxAndroidProviders.MatchedRouteProvider;
            terraMapConfiguration.NavigationProvider = mapboxAndroidProviders.NavigationProvider;

            return terraMapConfiguration;
        }
    }
}
