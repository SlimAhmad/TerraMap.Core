// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Views.Brokers.Loggings;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Views
{
    /// <summary>
    /// Creates view services for apps that don't use dependency injection, or that show the tiles
    /// of several clients.
    /// </summary>
    public static class TerraMapClientExtensions
    {
        /// <summary>
        /// Creates the view service that a map component needs to show the tiles of a client.
        /// </summary>
        /// <param name="terraMapClient">The client. The app keeps ownership of it.</param>
        /// <param name="loggerFactory">The factory of the loggers, or null for no logs.</param>
        /// <returns>The view service.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="terraMapClient"/> is null.
        /// </exception>
        public static IMapViewService CreateMapViewService(
            this ITerraMapClient terraMapClient,
            ILoggerFactory loggerFactory = null)
        {
            ArgumentNullException.ThrowIfNull(terraMapClient);
            ILoggerFactory usedLoggerFactory = loggerFactory ?? NullLoggerFactory.Instance;
            var loggingBroker = new LoggingBroker(usedLoggerFactory.CreateLogger<LoggingBroker>());

            return new MapViewService(terraMapClient.CapabilityClient, loggingBroker);
        }
    }
}
