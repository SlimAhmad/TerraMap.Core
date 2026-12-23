// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Clients.GeofenceAlerts;
using TerraMap.Core.Clients.Geofences;
using TerraMap.Core.Clients.FleetPlans;
using TerraMap.Core.Clients.Locations;
using TerraMap.Core.Clients.MatchedRoutes;
using TerraMap.Core.Clients.NavigationSessions;
using TerraMap.Core.Clients.OfflineRegions;
using TerraMap.Core.Clients.OptimizedRoutes;
using TerraMap.Core.Clients.Places;
using TerraMap.Core.Clients.RouteMatrices;
using TerraMap.Core.Clients.Routes;
using TerraMap.Core.Clients.Tiles;
using TerraMap.Core.Clients.VehicleLocations;

namespace TerraMap.Core.Clients.TerraMaps
{
    /// <summary>
    /// Defines the entry point to TerraMap.
    /// </summary>
    public interface ITerraMapClient : IAsyncDisposable
    {
        /// <summary>
        /// Gets the client for what the registered providers can do.
        /// </summary>
        ICapabilityClient CapabilityClient { get; }

        /// <summary>
        /// Gets the client for routes.
        /// </summary>
        IRouteClient RouteClient { get; }

        /// <summary>
        /// Gets the client for places and addresses.
        /// </summary>
        IPlaceClient PlaceClient { get; }

        /// <summary>
        /// Gets the client for optimized routes.
        /// </summary>
        IOptimizedRouteClient OptimizedRouteClient { get; }

        /// <summary>
        /// Gets the client for fleet plans.
        /// </summary>
        IFleetPlanClient FleetPlanClient { get; }

        /// <summary>
        /// Gets the client for route matrices.
        /// </summary>
        IRouteMatrixClient RouteMatrixClient { get; }

        /// <summary>
        /// Gets the client for matching recorded traces to roads.
        /// </summary>
        IMatchedRouteClient MatchedRouteClient { get; }

        /// <summary>
        /// Gets the client for the location of a device or vehicle.
        /// </summary>
        ILocationClient LocationClient { get; }

        /// <summary>
        /// Gets the client for the locations of many vehicles.
        /// </summary>
        IVehicleLocationClient VehicleLocationClient { get; }

        /// <summary>
        /// Gets the client for geofences.
        /// </summary>
        IGeofenceClient GeofenceClient { get; }

        /// <summary>
        /// Gets the client that tells when vehicles enter and leave geofences.
        /// </summary>
        IGeofenceAlertClient GeofenceAlertClient { get; }

        /// <summary>
        /// Gets the client for maps that work without a network.
        /// </summary>
        IOfflineRegionClient OfflineRegionClient { get; }

        /// <summary>
        /// Gets the client for turn-by-turn navigation.
        /// </summary>
        INavigationClient NavigationClient { get; }

        /// <summary>
        /// Gets the client for map tiles.
        /// </summary>
        ITileClient TileClient { get; }
    }
}
