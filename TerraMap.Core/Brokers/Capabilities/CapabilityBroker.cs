// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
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
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Brokers.Capabilities
{
    internal class CapabilityBroker : ICapabilityBroker
    {
        private readonly ITileProvider tileProvider;
        private readonly IAddressProvider addressProvider;
        private readonly IFleetPlanProvider fleetPlanProvider;
        private readonly ILocationProvider locationProvider;
        private readonly IMatchedRouteProvider matchedRouteProvider;
        private readonly INavigationProvider navigationProvider;
        private readonly IOptimizedRouteProvider optimizedRouteProvider;
        private readonly IPlaceProvider placeProvider;
        private readonly IPlaceSuggestionProvider placeSuggestionProvider;
        private readonly IRouteMatrixProvider routeMatrixProvider;
        private readonly IRouteProvider routeProvider;
        private readonly IVehicleLocationProvider vehicleLocationProvider;

        public CapabilityBroker(
            ITileProvider tileProvider = null,
            IAddressProvider addressProvider = null,
            IFleetPlanProvider fleetPlanProvider = null,
            ILocationProvider locationProvider = null,
            IMatchedRouteProvider matchedRouteProvider = null,
            INavigationProvider navigationProvider = null,
            IOptimizedRouteProvider optimizedRouteProvider = null,
            IPlaceProvider placeProvider = null,
            IPlaceSuggestionProvider placeSuggestionProvider = null,
            IRouteMatrixProvider routeMatrixProvider = null,
            IRouteProvider routeProvider = null,
            IVehicleLocationProvider vehicleLocationProvider = null)
        {
            this.tileProvider = tileProvider;
            this.addressProvider = addressProvider;
            this.fleetPlanProvider = fleetPlanProvider;
            this.locationProvider = locationProvider;
            this.matchedRouteProvider = matchedRouteProvider;
            this.navigationProvider = navigationProvider;
            this.optimizedRouteProvider = optimizedRouteProvider;
            this.placeProvider = placeProvider;
            this.placeSuggestionProvider = placeSuggestionProvider;
            this.routeMatrixProvider = routeMatrixProvider;
            this.routeProvider = routeProvider;
            this.vehicleLocationProvider = vehicleLocationProvider;
        }

        public async ValueTask<MapCapabilities> GetMapCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return new MapCapabilities
            {
                TileProviderName = this.tileProvider?.Name,
                Tiles = this.tileProvider?.Capabilities,
                AddressProviderName = this.addressProvider?.Name,
                Addresses = this.addressProvider?.Capabilities,
                FleetPlanProviderName = this.fleetPlanProvider?.Name,
                FleetPlans = this.fleetPlanProvider?.Capabilities,
                LocationProviderName = this.locationProvider?.Name,
                Locations = this.locationProvider?.Capabilities,
                MatchedRouteProviderName = this.matchedRouteProvider?.Name,
                MatchedRoutes = this.matchedRouteProvider?.Capabilities,
                NavigationProviderName = this.navigationProvider?.Name,
                Navigation = this.navigationProvider?.Capabilities,
                OptimizedRouteProviderName = this.optimizedRouteProvider?.Name,
                OptimizedRoutes = this.optimizedRouteProvider?.Capabilities,
                PlaceProviderName = this.placeProvider?.Name,
                Places = this.placeProvider?.Capabilities,
                PlaceSuggestionProviderName = this.placeSuggestionProvider?.Name,
                PlaceSuggestions = this.placeSuggestionProvider?.Capabilities,
                RouteMatrixProviderName = this.routeMatrixProvider?.Name,
                RouteMatrices = this.routeMatrixProvider?.Capabilities,
                RouteProviderName = this.routeProvider?.Name,
                Routes = this.routeProvider?.Capabilities,
                VehicleLocationProviderName = this.vehicleLocationProvider?.Name,
                VehicleLocations = this.vehicleLocationProvider?.Capabilities
            };
        }
    }
}
