// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Describes what a navigation provider can do.
    /// </summary>
    public class NavigationCapabilities
    {
        /// <summary>
        /// Gets or sets the ways to travel that the provider supports.
        /// </summary>
        public List<RouteProfile> Profiles { get; set; }

        /// <summary>
        /// Gets or sets whether the provider speaks the instructions.
        /// </summary>
        public bool IsVoiceSupported { get; set; }

        /// <summary>
        /// Gets or sets the credit that must be visible during a trip, or null.
        /// </summary>
        public string Attribution { get; set; }
    }
}
