// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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

namespace TerraMap.Core.Models.Services.Foundations.Capabilities
{
    /// <summary>
    /// Describes what the registered providers can do. A provider type that isn't registered
    /// has null capabilities.
    /// </summary>
    public class MapCapabilities
    {
        /// <summary>
        /// Gets or sets the name of the registered tile provider, or null.
        /// </summary>
        public string TileProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered tile provider can do, or null.
        /// </summary>
        public TileCapabilities Tiles { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered address provider, or null.
        /// </summary>
        public string AddressProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered address provider can do, or null.
        /// </summary>
        public AddressCapabilities Addresses { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered fleet plan provider, or null.
        /// </summary>
        public string FleetPlanProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered fleet plan provider can do, or null.
        /// </summary>
        public FleetPlanCapabilities FleetPlans { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered location provider, or null.
        /// </summary>
        public string LocationProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered location provider can do, or null.
        /// </summary>
        public LocationCapabilities Locations { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered matched route provider, or null.
        /// </summary>
        public string MatchedRouteProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered matched route provider can do, or null.
        /// </summary>
        public MatchedRouteCapabilities MatchedRoutes { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered navigation provider, or null.
        /// </summary>
        public string NavigationProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered navigation provider can do, or null.
        /// </summary>
        public NavigationCapabilities Navigation { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered optimized route provider, or null.
        /// </summary>
        public string OptimizedRouteProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered optimized route provider can do, or null.
        /// </summary>
        public OptimizedRouteCapabilities OptimizedRoutes { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered place provider, or null.
        /// </summary>
        public string PlaceProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered place provider can do, or null.
        /// </summary>
        public PlaceCapabilities Places { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered place suggestion provider, or null.
        /// </summary>
        public string PlaceSuggestionProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered place suggestion provider can do, or null.
        /// </summary>
        public PlaceSuggestionCapabilities PlaceSuggestions { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered route matrix provider, or null.
        /// </summary>
        public string RouteMatrixProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered route matrix provider can do, or null.
        /// </summary>
        public RouteMatrixCapabilities RouteMatrices { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered route provider, or null.
        /// </summary>
        public string RouteProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered route provider can do, or null.
        /// </summary>
        public RouteCapabilities Routes { get; set; }

        /// <summary>
        /// Gets or sets the name of the registered vehicle location provider, or null.
        /// </summary>
        public string VehicleLocationProviderName { get; set; }

        /// <summary>
        /// Gets or sets what the registered vehicle location provider can do, or null.
        /// </summary>
        public LocationCapabilities VehicleLocations { get; set; }
    }
}
