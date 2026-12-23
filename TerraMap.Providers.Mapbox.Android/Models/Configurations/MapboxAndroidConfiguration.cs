// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Android.Models.Configurations
{
    /// <summary>
    /// Holds the settings of Mapbox's search and navigation on Android.
    /// </summary>
    public class MapboxAndroidConfiguration
    {
        /// <summary>
        /// Gets or sets the public access token, which starts with "pk.".
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets where the locations for navigation come from, or null for the phone's own.
        /// </summary>
        public ILocationProvider LocationProvider { get; set; }

        /// <summary>
        /// Gets or sets whether <see cref="LocationProvider"/> gives made-up locations now, such as those
        /// of a test drive. Mapbox asks apps to tell them apart from real ones. It can change at any time.
        /// </summary>
        public bool AreLocationsSimulated { get; set; }

        /// <summary>
        /// Gets or sets what speaks the instructions, or null to stay silent.
        /// </summary>
        public IVoiceProvider VoiceProvider { get; set; }

        /// <summary>
        /// Gets or sets whether navigation goes on while the app is in the background. Android then shows
        /// a notification, and the app needs the FOREGROUND_SERVICE_LOCATION permission.
        /// </summary>
        public bool IsBackgroundNavigationAllowed { get; set; }

        /// <summary>
        /// Gets or sets whether driving routes avoid current traffic.
        /// </summary>
        public bool IsTrafficIncluded { get; set; } = true;

        /// <summary>
        /// Gets or sets the credit that apps must show with the results.
        /// </summary>
        public string Attribution { get; set; } = "© Mapbox © OpenStreetMap";

        /// <summary>
        /// Gets or sets how long to wait for an answer.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Gets or sets where to write logs, or null to write none.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
