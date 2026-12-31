// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation;
using TerraMap.Navigation.Models.Configurations;
using TerraMap.Providers.Nominatim;
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.Osrm;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Providers.Valhalla;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Vroom;
using TerraMap.Providers.Vroom.Models.Configurations;

namespace TerraMap.Setups
{
    /// <summary>
    /// Sets up the providers of TerraMap in one line each. A later call replaces what an earlier call
    /// set for the same purpose.
    /// </summary>
    public static class TerraMapConfigurationExtensions
    {
        /// <summary>
        /// Shows the raster tiles of the public OpenStreetMap server, which is for light use only.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="userAgent">The name and version of the app, for example "FleetApp/1.0".</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseOpenStreetMap(
            this TerraMapConfiguration terraMapConfiguration,
            string userAgent)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Shows raster tiles of any server that uses the addresses of OpenStreetMap, such as your own.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="openStreetMapConfiguration">The server and its limits.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseOpenStreetMap(
            this TerraMapConfiguration terraMapConfiguration,
            OpenStreetMapConfiguration openStreetMapConfiguration)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets driving routes, stop orders, travel times and matched traces from an OSRM server.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="serverUrl">The address of the server, for example "http://localhost:5000".</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseOsrm(
            this TerraMapConfiguration terraMapConfiguration,
            string serverUrl)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets routes, stop orders, travel times and matched traces from OSRM, with a server for each way
        /// to travel.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="osrmConfiguration">The server and its limits.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseOsrm(
            this TerraMapConfiguration terraMapConfiguration,
            OsrmConfiguration osrmConfiguration)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets routes, stop orders and travel times from a Valhalla server, also for trucks.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="serverUrl">The address of the server, for example "http://localhost:8002".</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseValhalla(
            this TerraMapConfiguration terraMapConfiguration,
            string serverUrl)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets routes, stop orders and travel times from a Valhalla server with other limits.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="valhallaConfiguration">The server and its limits.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseValhalla(
            this TerraMapConfiguration terraMapConfiguration,
            ValhallaConfiguration valhallaConfiguration)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets plans for a fleet of vehicles from a VROOM server.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="serverUrl">The address of the server, for example "http://localhost:3000".</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseVroom(
            this TerraMapConfiguration terraMapConfiguration,
            string serverUrl)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets plans for a fleet of vehicles from a VROOM server with other limits.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="vroomConfiguration">The server and its limits.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseVroom(
            this TerraMapConfiguration terraMapConfiguration,
            VroomConfiguration vroomConfiguration)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Finds addresses and places with a Nominatim server.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="serverUrl">The address of the server, for example "http://localhost:8080".</param>
        /// <param name="userAgent">The name and version of the app, for example "FleetApp/1.0".</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseNominatim(
            this TerraMapConfiguration terraMapConfiguration,
            string serverUrl,
            string userAgent)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Finds addresses and places with a Nominatim server and other settings.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="nominatimConfiguration">The server and its limits.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static TerraMapConfiguration UseNominatim(
            this TerraMapConfiguration terraMapConfiguration,
            NominatimConfiguration nominatimConfiguration)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Guides trips turn by turn along the routes of the route provider that is already set.
        /// </summary>
        /// <param name="terraMapConfiguration">The settings to change.</param>
        /// <param name="locationProvider">The source of the locations of the traveller.</param>
        /// <param name="voiceProvider">What speaks the instructions, or null for a silent trip.</param>
        /// <returns>The same settings, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when no route provider is set.</exception>
        public static TerraMapConfiguration UseNavigation(
            this TerraMapConfiguration terraMapConfiguration,
            ILocationProvider locationProvider,
            IVoiceProvider voiceProvider = null)
        {
            throw new NotImplementedException();
        }
    }
}
