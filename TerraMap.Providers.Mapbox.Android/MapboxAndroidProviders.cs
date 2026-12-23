// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Android.Content;
using Com.Mapbox.Common;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Android
{
    /// <summary>
    /// Gives TerraMap search, routes and turn-by-turn navigation on Android through Mapbox's own phone
    /// SDKs, which is the only way that Mapbox's terms allow in a mobile app.
    /// </summary>
    /// <remarks>
    /// Create one for the whole app, because Mapbox allows one navigation engine at a time. The terms
    /// forbid storing the results, and the app must show Mapbox's logo and credit.
    /// </remarks>
    public sealed class MapboxAndroidProviders : IDisposable
    {
        private readonly MapboxNavigationEngine mapboxNavigationEngine;
        private readonly MapboxPlaceProvider mapboxPlaceProvider;
        private readonly MapboxAddressProvider mapboxAddressProvider;
        private readonly MapboxRouteProvider mapboxRouteProvider;
        private readonly MapboxMatchedRouteProvider mapboxMatchedRouteProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapboxAndroidProviders"/> class.
        /// </summary>
        /// <param name="mapboxAndroidConfiguration">The access token and app settings to use.</param>
        /// <param name="context">The app or any of its activities.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the access token is missing or secret.
        /// </exception>
        public MapboxAndroidProviders(
            MapboxAndroidConfiguration mapboxAndroidConfiguration,
            Context context)
        {
            ArgumentNullException.ThrowIfNull(mapboxAndroidConfiguration);
            ArgumentNullException.ThrowIfNull(context);
            ArgumentException.ThrowIfNullOrWhiteSpace(mapboxAndroidConfiguration.AccessToken);
            AccessTokenRules.ThrowIfSecret(mapboxAndroidConfiguration.AccessToken);

            MapboxOptions.AccessToken = mapboxAndroidConfiguration.AccessToken;
            MapboxConfiguration mapboxConfiguration = CreateMapboxConfiguration(mapboxAndroidConfiguration);

            this.mapboxNavigationEngine =
                new MapboxNavigationEngine(mapboxAndroidConfiguration, context.ApplicationContext);

            var mapboxBroker = new AndroidMapboxBroker(mapboxAndroidConfiguration, this.mapboxNavigationEngine);
            this.mapboxPlaceProvider = new MapboxPlaceProvider(mapboxConfiguration, mapboxBroker);
            this.mapboxAddressProvider = new MapboxAddressProvider(mapboxConfiguration, mapboxBroker);
            this.mapboxRouteProvider = new MapboxRouteProvider(mapboxConfiguration, mapboxBroker);

            this.mapboxMatchedRouteProvider =
                new MapboxMatchedRouteProvider(mapboxConfiguration, mapboxBroker);

            PlaceSuggestionProvider = new MapboxPlaceSuggestionProvider(
                mapboxConfiguration,
                new AndroidMapboxSuggestionBroker(mapboxAndroidConfiguration));

            NavigationProvider = new MapboxNavigationProvider(
                mapboxConfiguration,
                mapboxAndroidConfiguration.VoiceProvider,
                new AndroidMapboxTripBroker(mapboxAndroidConfiguration, this.mapboxNavigationEngine));
        }

        /// <summary>
        /// Gets the provider that suggests places while a person types.
        /// </summary>
        public IPlaceSuggestionProvider PlaceSuggestionProvider { get; }

        /// <summary>
        /// Gets the provider that finds places, such as shops and restaurants.
        /// </summary>
        public IPlaceProvider PlaceProvider => this.mapboxPlaceProvider;

        /// <summary>
        /// Gets the provider that finds addresses, and the address of a coordinate.
        /// </summary>
        public IAddressProvider AddressProvider => this.mapboxAddressProvider;

        /// <summary>
        /// Gets the provider that plans routes.
        /// </summary>
        public IRouteProvider RouteProvider => this.mapboxRouteProvider;

        /// <summary>
        /// Gets the provider that finds the roads that a recorded trace followed.
        /// </summary>
        public IMatchedRouteProvider MatchedRouteProvider => this.mapboxMatchedRouteProvider;

        /// <summary>
        /// Gets the provider that guides a trip turn by turn with Mapbox's own engine.
        /// </summary>
        public INavigationProvider NavigationProvider { get; }

        /// <summary>
        /// Stops any trip and closes Mapbox's navigation engine.
        /// </summary>
        public void Dispose() =>
            this.mapboxNavigationEngine.Dispose();

        private static MapboxConfiguration CreateMapboxConfiguration(
            MapboxAndroidConfiguration mapboxAndroidConfiguration)
        {
            return new MapboxConfiguration
            {
                AccessToken = mapboxAndroidConfiguration.AccessToken,
                IsTrafficIncluded = mapboxAndroidConfiguration.IsTrafficIncluded,
                Attribution = mapboxAndroidConfiguration.Attribution,
                Timeout = mapboxAndroidConfiguration.Timeout,
                LoggerFactory = mapboxAndroidConfiguration.LoggerFactory
            };
        }
    }
}
