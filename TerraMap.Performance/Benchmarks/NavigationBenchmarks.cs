// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Performance.Brokers;

namespace TerraMap.Performance.Benchmarks
{
    public class NavigationBenchmarks
    {
        private TerraMapClient terraMapClient;
        private Guid navigationSessionId;

        [Params(100, 10_000)]
        public int RoutePoints { get; set; }

        [GlobalSetup]
        public async Task SetupAsync()
        {
            var navigationConfiguration = new NavigationConfiguration
            {
                RouteProvider = new LocalRouteProvider(RoutePoints),
                LocationProvider = new LocalLocationProvider()
            };

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.NavigationProvider = new ManagedNavigationProvider(navigationConfiguration);
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);

            // Long enough that the trip doesn't arrive while it's measured.
            var navigationRequest = new NavigationRequest
            {
                Waypoints = [new Coordinate { Latitude = 0, Longitude = 90 }],
                Profile = RouteProfile.Driving
            };

            NavigationSession navigationSession =
                await this.terraMapClient.NavigationClient.StartNavigationSessionAsync(navigationRequest);

            this.navigationSessionId = navigationSession.Id;
        }

        [Benchmark(Description = "Follow one GPS location")]
        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync() =>
            this.terraMapClient.NavigationClient.RetrieveNavigationProgressAsync(this.navigationSessionId);

        [GlobalCleanup]
        public async Task CleanUpAsync()
        {
            NavigationProgress navigationProgress = await RetrieveNavigationProgressAsync();

            if (navigationProgress.Status is not NavigationStatus.OnRoute)
            {
                throw new InvalidOperationException("The trip left its route, so the measurement is wrong.");
            }

            await this.terraMapClient.NavigationClient.StopNavigationSessionAsync(this.navigationSessionId);
            await this.terraMapClient.DisposeAsync();
        }
    }
}
