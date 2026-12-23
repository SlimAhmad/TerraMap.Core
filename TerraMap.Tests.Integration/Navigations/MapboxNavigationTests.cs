// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Providers.LocationFeed;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.Mapbox;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Navigations
{
    /// <summary>
    /// Asks Mapbox itself, so the test needs the environment variable TERRAMAP_MAPBOX_TOKEN.
    /// </summary>
    public class MapboxNavigationTests
    {
        private const int LocationsPerSegment = 5;

        [Theory]
        [InlineData(RouteProfile.Driving)]
        [InlineData(RouteProfile.Walking)]
        public async Task ShouldGuideTravellerWithRouteFromMapboxAsync(RouteProfile routeProfile)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            using var mapboxRouteProvider = new MapboxRouteProvider(MapboxBroker.CreateMapboxConfiguration());
            var locationFeedProvider = new LocationFeedProvider(new LocationFeedConfiguration());

            var navigationConfiguration = new NavigationConfiguration
            {
                RouteProvider = mapboxRouteProvider,
                LocationProvider = locationFeedProvider
            };

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.NavigationProvider = new ManagedNavigationProvider(navigationConfiguration);
            await using var terraMapClient = new TerraMapClient(terraMapConfiguration);
            var start = new Coordinate { Latitude = 6.5095, Longitude = 3.3711 };
            await locationFeedProvider.AddLocationAsync(CreateLocation(start, time), cancellationToken);

            var navigationRequest = new NavigationRequest
            {
                Waypoints = [new Coordinate { Latitude = 6.5170, Longitude = 3.3760 }],
                Profile = routeProfile,
                Language = "en"
            };

            // when
            NavigationSession navigationSession =
                await terraMapClient.NavigationClient.StartNavigationSessionAsync(
                    navigationRequest,
                    cancellationToken);

            var progresses = new List<NavigationProgress>();

            foreach (Coordinate coordinate in CreateTrace(navigationSession.Route))
            {
                time = time.AddSeconds(2);
                await locationFeedProvider.AddLocationAsync(CreateLocation(coordinate, time), cancellationToken);

                progresses.Add(await terraMapClient.NavigationClient.RetrieveNavigationProgressAsync(
                    navigationSession.Id,
                    cancellationToken));

                if (progresses[^1].Status is NavigationStatus.Arrived)
                {
                    break;
                }
            }

            // then
            progresses[^1].Status.Should().Be(NavigationStatus.Arrived);

            progresses.SkipLast(1).Should().OnlyContain(progress =>
                progress.Status == NavigationStatus.OnRoute);

            progresses[0].RemainingDistanceInMeters.Should().BeGreaterThan(900);
        }

        private static IEnumerable<Coordinate> CreateTrace(Route route)
        {
            return
                from segment in route.Path.Coordinates.Zip(route.Path.Coordinates.Skip(1))
                from index in Enumerable.Range(start: 1, count: LocationsPerSegment)
                let fraction = (double)index / LocationsPerSegment
                select new Coordinate
                {
                    Latitude = double.Lerp(segment.First.Latitude, segment.Second.Latitude, fraction),
                    Longitude = double.Lerp(segment.First.Longitude, segment.Second.Longitude, fraction)
                };
        }

        private static Location CreateLocation(Coordinate coordinate, DateTimeOffset recordedAt)
        {
            return new Location
            {
                Coordinate = coordinate,
                RecordedAt = recordedAt,
                AccuracyInMeters = 5
            };
        }
    }
}
