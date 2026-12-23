// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Reflection;
using Android.App;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.LocationFeed;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.Mapbox.Android;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Brokers.Places;

namespace TerraMap.Samples.Maui.Brokers.Mapboxes
{
    /// <summary>
    /// Creates the search and the navigation of the sample: Mapbox's phone SDKs if the app was built
    /// with an access token, and Nominatim and OSRM otherwise. An app needs one for its whole life.
    /// </summary>
    public sealed class MapboxBroker
    {
        private static readonly string mapboxAccessToken =
            typeof(MapboxBroker).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Single(attribute => attribute.Key == "MapboxAccessToken").Value;

        private readonly IVoiceProvider voiceProvider;
        private readonly LocationFeedProvider locationFeedProvider;
        private readonly MapboxAndroidConfiguration mapboxAndroidConfiguration;
        private readonly MapboxAndroidProviders mapboxAndroidProviders;

        public MapboxBroker(IVoiceProvider voiceProvider)
        {
            this.voiceProvider = voiceProvider;

            if (string.IsNullOrEmpty(mapboxAccessToken))
            {
                return;
            }

            this.locationFeedProvider = new LocationFeedProvider(new LocationFeedConfiguration());

            this.mapboxAndroidConfiguration = new MapboxAndroidConfiguration
            {
                AccessToken = mapboxAccessToken,
                LocationProvider = this.locationFeedProvider,
                VoiceProvider = voiceProvider
            };

            this.mapboxAndroidProviders =
                new MapboxAndroidProviders(this.mapboxAndroidConfiguration, Application.Context);
        }

        public PlaceBroker CreatePlaceBroker()
        {
            return this.mapboxAndroidProviders is null
                ? new PlaceBroker()
                : new PlaceBroker(
                    this.mapboxAndroidProviders.PlaceProvider,
                    this.mapboxAndroidProviders.PlaceSuggestionProvider);
        }

        public NavigationBroker CreateNavigationBroker()
        {
            return this.mapboxAndroidProviders is null
                ? new NavigationBroker(this.voiceProvider)
                : new NavigationBroker(
                    this.mapboxAndroidProviders.RouteProvider,
                    this.mapboxAndroidProviders.NavigationProvider,
                    this.locationFeedProvider,
                    simulationChanged: isSimulated =>
                        this.mapboxAndroidConfiguration.AreLocationsSimulated = isSimulated);
        }
    }
}
