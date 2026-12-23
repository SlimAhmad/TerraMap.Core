// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Providers.Mapbox.Models.Configurations;

namespace TerraMap.Tests.Integration.Brokers
{
    internal static class MapboxBroker
    {
        /// <summary>
        /// Skips the test if there is no access token, because Mapbox answers nobody without one.
        /// </summary>
        public static MapboxConfiguration CreateMapboxConfiguration()
        {
            string accessToken = Environment.GetEnvironmentVariable("TERRAMAP_MAPBOX_TOKEN");

            Assert.SkipWhen(
                string.IsNullOrEmpty(accessToken),
                reason: "Set TERRAMAP_MAPBOX_TOKEN to ask Mapbox.");

            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = accessToken;

            return mapboxConfiguration;
        }
    }
}
