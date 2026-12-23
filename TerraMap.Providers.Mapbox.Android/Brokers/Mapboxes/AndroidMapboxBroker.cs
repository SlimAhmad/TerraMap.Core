// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Api.Directions.V5;
using Com.Mapbox.Search;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Mapbox's phone SDKs have no calls for these, and its terms rule out the web API in mobile apps.
    internal sealed partial class AndroidMapboxBroker : IMapboxBroker
    {
        private const string SuccessCode = "Ok";
        private readonly Lazy<ISearchEngine> searchEngine;
        private readonly MapboxNavigationEngine mapboxNavigationEngine;
        private readonly string drivingProfileName;
        private readonly TimeSpan timeout;

        public AndroidMapboxBroker(
            MapboxAndroidConfiguration mapboxAndroidConfiguration,
            MapboxNavigationEngine mapboxNavigationEngine)
        {
            this.searchEngine = new Lazy<ISearchEngine>(CreateSearchEngine);
            this.mapboxNavigationEngine = mapboxNavigationEngine;
            this.drivingProfileName = GetDrivingProfileName(mapboxAndroidConfiguration);
            this.timeout = mapboxAndroidConfiguration.Timeout;
        }

        public ValueTask<MapboxTile> GetTileAsync(
            int zoom,
            long x,
            long y,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Mapbox's map draws its own tiles on Android.");

        public ValueTask<MapboxTableResponse> GetTableResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string sources,
            string destinations,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Mapbox has no route matrix for mobile apps.");

        public ValueTask<MapboxTripResponse> GetTripResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isRoundTrip,
            string language,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("Mapbox has no stop ordering for mobile apps.");

        internal static ISearchEngine CreateSearchEngine() =>
            ISearchEngine.CreateSearchEngine(ApiType.SearchBox, new SearchEngineSettings.Builder().Build());

        internal static string GetDrivingProfileName(MapboxAndroidConfiguration mapboxAndroidConfiguration)
        {
            return mapboxAndroidConfiguration.IsTrafficIncluded
                ? DirectionsCriteria.ProfileDrivingTraffic
                : DirectionsCriteria.ProfileDriving;
        }

        internal static string GetProfileName(RouteProfile routeProfile, string drivingProfileName)
        {
            return routeProfile is RouteProfile.Driving
                ? drivingProfileName
                : routeProfile.ToString().ToLowerInvariant();
        }
    }
}
