// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Providers.LocationFeed;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.Osrm;
using TerraMap.Providers.Osrm.Models.Configurations;

namespace TerraMap.Samples.Avalonia.Brokers.Navigations
{
    /// <summary>
    /// Navigates. Without providers it uses TerraMap's own engine with routes from the public OSRM demo
    /// server, which is for trying things out, with one request a second at most. A real app needs its
    /// own server.
    /// </summary>
    public sealed class NavigationBroker : IAsyncDisposable
    {
        private const string RouteServerUrl = "https://router.project-osrm.org";
        private const string UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";
        private readonly LocationFeedProvider locationFeedProvider;
        private readonly Action<bool> simulationChanged;
        private readonly TerraMapClient terraMapClient;

        /// <param name="voiceProvider">Speaks the instructions. With null, the trips are silent.</param>
        public NavigationBroker(IVoiceProvider voiceProvider = null)
        {
            var osrmConfiguration = new OsrmConfiguration();
            osrmConfiguration.UserAgent = UserAgent;
            osrmConfiguration.ServerUrls[RouteProfile.Driving] = RouteServerUrl;
            var routeProvider = new OsrmRouteProvider(osrmConfiguration);
            this.locationFeedProvider = new LocationFeedProvider(new LocationFeedConfiguration());
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = routeProvider;

            terraMapConfiguration.NavigationProvider =
                new ManagedNavigationProvider(new NavigationConfiguration
                {
                    RouteProvider = routeProvider,
                    LocationProvider = this.locationFeedProvider,
                    VoiceProvider = voiceProvider
                });

            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        /// <param name="locationFeedProvider">Passes the locations of the app to the navigation.</param>
        /// <param name="simulationChanged">
        /// Learns before each trip whether its locations are simulated.
        /// </param>
        public NavigationBroker(
            IRouteProvider routeProvider,
            INavigationProvider navigationProvider,
            LocationFeedProvider locationFeedProvider,
            Action<bool> simulationChanged)
        {
            this.locationFeedProvider = locationFeedProvider;
            this.simulationChanged = simulationChanged;
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = routeProvider;
            terraMapConfiguration.NavigationProvider = navigationProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

        public async ValueTask AddLocationAsync(Location location) =>
            await this.locationFeedProvider.AddLocationAsync(location);

        public ValueTask<Route> GetFastestRouteAsync(
            Coordinate start,
            Coordinate destination,
            CancellationToken cancellationToken)
        {
            var routeRequest = new RouteRequest
            {
                Waypoints = new List<Coordinate> { start, destination },
                Profile = RouteProfile.Driving,
                Language = "en"
            };

            return this.terraMapClient.RouteClient.RetrieveFastestRouteAsync(routeRequest, cancellationToken);
        }

        public ValueTask<NavigationSession> StartTripAsync(
            Coordinate destination,
            bool isSimulated,
            CancellationToken cancellationToken)
        {
            this.simulationChanged?.Invoke(isSimulated);

            var navigationRequest = new NavigationRequest
            {
                Waypoints = new List<Coordinate> { destination },
                Profile = RouteProfile.Driving,
                Language = "en"
            };

            return this.terraMapClient.NavigationClient.StartNavigationSessionAsync(
                navigationRequest,
                cancellationToken);
        }

        public ValueTask<NavigationProgress> GetNextProgressAsync(
            Guid tripId,
            CancellationToken cancellationToken) =>
            this.terraMapClient.NavigationClient.RetrieveNavigationProgressAsync(tripId, cancellationToken);

        public async ValueTask StopTripAsync(Guid tripId) =>
            await this.terraMapClient.NavigationClient.StopNavigationSessionAsync(tripId);

        public ValueTask DisposeAsync() =>
            this.terraMapClient.DisposeAsync();
    }
}
