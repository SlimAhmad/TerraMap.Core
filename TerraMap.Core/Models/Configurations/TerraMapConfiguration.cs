// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.Logging;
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

namespace TerraMap.Core.Models.Configurations
{
    /// <summary>
    /// Represents the providers and settings of one TerraMap client.
    /// </summary>
    public class TerraMapConfiguration
    {
        /// <summary>
        /// Gets or sets the source of map tiles, or null if the app doesn't use tiles.
        /// </summary>
        public ITileProvider TileProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of routes, or null if the app doesn't use routes.
        /// </summary>
        public IRouteProvider RouteProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of addresses, or null if the app doesn't use addresses.
        /// </summary>
        public IAddressProvider AddressProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of places, or null if the app doesn't use places.
        /// </summary>
        public IPlaceProvider PlaceProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of suggestions while someone types, or null if the app doesn't use
        /// them.
        /// </summary>
        public IPlaceSuggestionProvider PlaceSuggestionProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of optimized routes, or null if the app doesn't use them.
        /// </summary>
        public IOptimizedRouteProvider OptimizedRouteProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of fleet plans, or null if the app doesn't use them.
        /// </summary>
        public IFleetPlanProvider FleetPlanProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of route matrices, or null if the app doesn't use them.
        /// </summary>
        public IRouteMatrixProvider RouteMatrixProvider { get; set; }

        /// <summary>
        /// Gets or sets what matches recorded traces to roads, or null if the app doesn't use it.
        /// </summary>
        public IMatchedRouteProvider MatchedRouteProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of locations, or null if the app doesn't use locations.
        /// </summary>
        public ILocationProvider LocationProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of the locations of many vehicles, or null if the app doesn't track
        /// them.
        /// </summary>
        public IVehicleLocationProvider VehicleLocationProvider { get; set; }

        /// <summary>
        /// Gets or sets the source of turn-by-turn navigation, or null if the app doesn't navigate.
        /// </summary>
        public INavigationProvider NavigationProvider { get; set; }

        /// <summary>
        /// Gets or sets how many bytes of tiles may be kept in memory. The default is 64 MiB.
        /// </summary>
        public long TileMemoryCacheSizeInBytes { get; set; } = 64 * 1024 * 1024;

        /// <summary>
        /// Gets or sets the path of the SQLite file that keeps tiles between runs, or null to
        /// keep none on disk. The folder must exist. Tiles are only stored if the tile provider's
        /// terms allow it, and apps that use different tile providers can share one file.
        /// </summary>
        public string TileStorageFilePath { get; set; }

        /// <summary>
        /// Gets or sets where TerraMap writes its logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
