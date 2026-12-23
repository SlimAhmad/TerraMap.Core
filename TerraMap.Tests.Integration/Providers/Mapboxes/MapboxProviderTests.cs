// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.Mapboxes
{
    /// <summary>
    /// Asks Mapbox itself, so the tests need the environment variable TERRAMAP_MAPBOX_TOKEN.
    /// </summary>
    public class MapboxProviderTests
    {
        private static readonly Coordinate yaba = new Coordinate { Latitude = 6.5095, Longitude = 3.3711 };

        private static readonly Coordinate victoriaIsland =
            new Coordinate { Latitude = 6.4281, Longitude = 3.4219 };

        private readonly MapboxConfiguration mapboxConfiguration = MapboxBroker.CreateMapboxConfiguration();

        [Theory]
        [InlineData(RouteProfile.Driving)]
        [InlineData(RouteProfile.Cycling)]
        [InlineData(RouteProfile.Walking)]
        public async Task ShouldGetRoutesFromMapboxAsync(RouteProfile routeProfile)
        {
            // given
            using var mapboxRouteProvider = new MapboxRouteProvider(this.mapboxConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints = [yaba, victoriaIsland],
                Profile = routeProfile,
                Language = "en"
            };

            // when
            List<Route> actualRoutes = await mapboxRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().NotBeEmpty();
            actualRoutes[0].DistanceInMeters.Should().BeInRange(10_000, 25_000);
            actualRoutes[0].Duration.Should().BePositive();
            List<RouteStep> actualSteps = actualRoutes[0].Legs.Single().Steps;
            actualSteps[0].ManeuverType.Should().Be(RouteManeuverType.Depart);
            actualSteps[^1].ManeuverType.Should().Be(RouteManeuverType.Arrive);
            actualSteps.Should().OnlyContain(step => string.IsNullOrWhiteSpace(step.Instruction) == false);
        }

        [Fact]
        public async Task ShouldGetRouteForTruckFromMapboxAsync()
        {
            // given
            using var mapboxRouteProvider = new MapboxRouteProvider(this.mapboxConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints = [yaba, victoriaIsland],
                Profile = RouteProfile.Driving,

                Vehicle = new RouteVehicle
                {
                    HeightInMeters = 3.8,
                    WidthInMeters = 2.5,
                    WeightInTonnes = 18
                }
            };

            // when
            List<Route> actualRoutes = await mapboxRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().NotBeEmpty();
            actualRoutes[0].DistanceInMeters.Should().BeInRange(10_000, 40_000);
        }

        [Fact]
        public async Task ShouldGetRouteMatrixFromMapboxAsync()
        {
            // given
            using var mapboxRouteMatrixProvider = new MapboxRouteMatrixProvider(this.mapboxConfiguration);

            var routeMatrixRequest = new RouteMatrixRequest
            {
                Origins = [yaba, victoriaIsland],
                Destinations = [victoriaIsland],
                Profile = RouteProfile.Driving
            };

            // when
            RouteMatrix actualRouteMatrix = await mapboxRouteMatrixProvider.GetRouteMatrixAsync(
                routeMatrixRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells[0].DistanceInMeters.Should().BeInRange(10_000, 25_000);
            actualRouteMatrix.Cells[0].Duration.Should().BePositive();
            actualRouteMatrix.Cells[1].DistanceInMeters.Should().BeLessThan(100);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldGetOptimizedRouteFromMapboxAsync(bool isRoundTrip)
        {
            // given
            using var mapboxOptimizedRouteProvider = new MapboxOptimizedRouteProvider(this.mapboxConfiguration);
            var ebuteMetta = new Coordinate { Latitude = 6.4926, Longitude = 3.3786 };
            var lagosIsland = new Coordinate { Latitude = 6.4541, Longitude = 3.3947 };

            var optimizedRouteRequest = new OptimizedRouteRequest
            {
                Stops = [yaba, lagosIsland, ebuteMetta, victoriaIsland],
                Profile = RouteProfile.Driving,
                IsRoundTrip = isRoundTrip,
                Language = "en"
            };

            // when
            OptimizedRoute actualOptimizedRoute =
                await mapboxOptimizedRouteProvider.GetOptimizedRouteAsync(
                    optimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualOptimizedRoute.StopIndexes[0].Should().Be(0);
            actualOptimizedRoute.StopIndexes.Should().BeEquivalentTo([0, 1, 2, 3]);
            actualOptimizedRoute.Route.Legs.Should().HaveCount(isRoundTrip ? 4 : 3);
            actualOptimizedRoute.Route.DistanceInMeters.Should().BeInRange(10_000, 60_000);
            actualOptimizedRoute.Route.Duration.Should().BePositive();
        }

        [Fact]
        public async Task ShouldGetMatchedRoutesFromMapboxAsync()
        {
            // given
            using var mapboxRouteProvider = new MapboxRouteProvider(this.mapboxConfiguration);
            using var mapboxMatchedRouteProvider = new MapboxMatchedRouteProvider(this.mapboxConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints = [yaba, victoriaIsland],
                Profile = RouteProfile.Driving
            };

            List<Route> routes = await mapboxRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            var matchedRouteRequest = new MatchedRouteRequest
            {
                Points = routes[0].Path.Coordinates.Take(20)
                    .Select(coordinate => new TracePoint { Coordinate = coordinate, AccuracyInMeters = 15 })
                        .ToList(),

                Profile = RouteProfile.Driving
            };

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await mapboxMatchedRouteProvider.GetMatchedRoutesAsync(
                    matchedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualMatchedRoutes.Should().NotBeEmpty();
            actualMatchedRoutes[0].DistanceInMeters.Should().BePositive();
        }

        [Fact]
        public async Task ShouldGetAddressesFromMapboxAsync()
        {
            // given
            using var mapboxAddressProvider = new MapboxAddressProvider(this.mapboxConfiguration);

            var addressRequest = new AddressRequest
            {
                Query = "Adeola Odeku Street, Lagos",
                CountryCodes = ["NG"],
                MaximumResultCount = 2
            };

            // when
            List<Address> actualAddresses = await mapboxAddressProvider.GetAddressesAsync(
                addressRequest,
                TestContext.Current.CancellationToken);

            // then
            actualAddresses.Should().NotBeEmpty().And.HaveCountLessThanOrEqualTo(2);
            actualAddresses[0].Text.Should().Contain("Odeku");
            actualAddresses[0].CountryCode.Should().Be("NG");
            actualAddresses[0].Coordinate.Latitude.Should().BeApproximately(6.43, precision: 0.1);
        }

        [Fact]
        public async Task ShouldGetAddressByCoordinateFromMapboxAsync()
        {
            // given
            using var mapboxAddressProvider = new MapboxAddressProvider(this.mapboxConfiguration);

            var addressRequest = new AddressRequest
            {
                Coordinate = victoriaIsland,
                MaximumResultCount = 1
            };

            // when
            List<Address> actualAddresses = await mapboxAddressProvider.GetAddressesAsync(
                addressRequest,
                TestContext.Current.CancellationToken);

            // then
            actualAddresses.Should().ContainSingle().Which.CountryCode.Should().Be("NG");
        }

        [Fact]
        public async Task ShouldGetPlacesFromMapboxAsync()
        {
            // given
            using var mapboxPlaceProvider = new MapboxPlaceProvider(this.mapboxConfiguration);

            var placeRequest = new PlaceRequest
            {
                Query = "hotel",
                Center = victoriaIsland,
                MaximumResultCount = 3
            };

            // when
            List<Place> actualPlaces = await mapboxPlaceProvider.GetPlacesAsync(
                placeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualPlaces.Should().NotBeEmpty().And.HaveCountLessThanOrEqualTo(3);

            actualPlaces.Should().OnlyContain(place =>
                Math.Abs(place.Coordinate.Latitude - victoriaIsland.Latitude) < 0.2
                    && Math.Abs(place.Coordinate.Longitude - victoriaIsland.Longitude) < 0.2);
        }
    }
}
