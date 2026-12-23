// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.Tiles;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Tests.Acceptance.Brokers;

namespace TerraMap.Core.Tests.Acceptance.Clients.Capabilities
{
    public class CapabilityClientTests
    {
        [Fact]
        public async Task ShouldRetrieveMapCapabilitiesAsync()
        {
            // given
            await using var clientBroker = new ClientBroker(
                tileServerUrl: "http://localhost",
                timeout: TimeSpan.FromSeconds(5));

            var expectedMapCapabilities = new MapCapabilities
            {
                TileProviderName = "WireMock",

                Tiles = new TileCapabilities
                {
                    MinimumZoom = 0,
                    MaximumZoom = 19,
                    TileSize = 256,
                    IsPersistentCachingAllowed = true,
                    IsOfflineDownloadAllowed = true,
                    Attribution = "WireMock contributors"
                }
            };

            // when
            MapCapabilities actualMapCapabilities =
                await clientBroker.RetrieveMapCapabilitiesAsync(TestContext.Current.CancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);
        }

        [Fact]
        public async Task ShouldRetrieveEmptyMapCapabilitiesIfNoProviderIsRegisteredAsync()
        {
            // given
            await using var terraMapClient = new TerraMapClient(new TerraMapConfiguration());
            var expectedMapCapabilities = new MapCapabilities();

            // when
            MapCapabilities actualMapCapabilities =
                await terraMapClient.CapabilityClient.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);
        }

        [Fact]
        public async Task ShouldRetrieveMapCapabilitiesOfAllProvidersAsync()
        {
            // given
            var expectedMapCapabilities = new MapCapabilities
            {
                AddressProviderName = "Addresss",
                Addresses = new AddressCapabilities(),

                FleetPlanProviderName = "FleetPlans",
                FleetPlans = new FleetPlanCapabilities(),

                LocationProviderName = "Locations",
                Locations = new LocationCapabilities(),

                MatchedRouteProviderName = "MatchedRoutes",
                MatchedRoutes = new MatchedRouteCapabilities(),

                NavigationProviderName = "Navigations",
                Navigation = new NavigationCapabilities(),

                OptimizedRouteProviderName = "OptimizedRoutes",
                OptimizedRoutes = new OptimizedRouteCapabilities(),

                PlaceProviderName = "Places",
                Places = new PlaceCapabilities(),

                PlaceSuggestionProviderName = "PlaceSuggestions",
                PlaceSuggestions = new PlaceSuggestionCapabilities(),

                RouteMatrixProviderName = "RouteMatrixs",
                RouteMatrices = new RouteMatrixCapabilities(),

                RouteProviderName = "Routes",
                Routes = new RouteCapabilities(),

                VehicleLocationProviderName = "VehicleLocations",
                VehicleLocations = new LocationCapabilities()
            };

            var terraMapConfiguration = new TerraMapConfiguration
            {
                AddressProvider = Mock.Of<IAddressProvider>(provider =>
                    provider.Name == expectedMapCapabilities.AddressProviderName
                        && provider.Capabilities == expectedMapCapabilities.Addresses),

                FleetPlanProvider = Mock.Of<IFleetPlanProvider>(provider =>
                    provider.Name == expectedMapCapabilities.FleetPlanProviderName
                        && provider.Capabilities == expectedMapCapabilities.FleetPlans),

                LocationProvider = Mock.Of<ILocationProvider>(provider =>
                    provider.Name == expectedMapCapabilities.LocationProviderName
                        && provider.Capabilities == expectedMapCapabilities.Locations),

                MatchedRouteProvider = Mock.Of<IMatchedRouteProvider>(provider =>
                    provider.Name == expectedMapCapabilities.MatchedRouteProviderName
                        && provider.Capabilities == expectedMapCapabilities.MatchedRoutes),

                NavigationProvider = Mock.Of<INavigationProvider>(provider =>
                    provider.Name == expectedMapCapabilities.NavigationProviderName
                        && provider.Capabilities == expectedMapCapabilities.Navigation),

                OptimizedRouteProvider = Mock.Of<IOptimizedRouteProvider>(provider =>
                    provider.Name == expectedMapCapabilities.OptimizedRouteProviderName
                        && provider.Capabilities == expectedMapCapabilities.OptimizedRoutes),

                PlaceProvider = Mock.Of<IPlaceProvider>(provider =>
                    provider.Name == expectedMapCapabilities.PlaceProviderName
                        && provider.Capabilities == expectedMapCapabilities.Places),

                PlaceSuggestionProvider = Mock.Of<IPlaceSuggestionProvider>(provider =>
                    provider.Name == expectedMapCapabilities.PlaceSuggestionProviderName
                        && provider.Capabilities == expectedMapCapabilities.PlaceSuggestions),

                RouteMatrixProvider = Mock.Of<IRouteMatrixProvider>(provider =>
                    provider.Name == expectedMapCapabilities.RouteMatrixProviderName
                        && provider.Capabilities == expectedMapCapabilities.RouteMatrices),

                RouteProvider = Mock.Of<IRouteProvider>(provider =>
                    provider.Name == expectedMapCapabilities.RouteProviderName
                        && provider.Capabilities == expectedMapCapabilities.Routes),

                VehicleLocationProvider = Mock.Of<IVehicleLocationProvider>(provider =>
                    provider.Name == expectedMapCapabilities.VehicleLocationProviderName
                        && provider.Capabilities == expectedMapCapabilities.VehicleLocations)
            };

            await using var terraMapClient = new TerraMapClient(terraMapConfiguration);

            // when
            MapCapabilities actualMapCapabilities =
                await terraMapClient.CapabilityClient.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);
        }
    }
}
