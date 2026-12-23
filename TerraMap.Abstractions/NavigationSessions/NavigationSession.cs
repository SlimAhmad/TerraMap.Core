// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Represents a trip with turn-by-turn instructions.
    /// </summary>
    public class NavigationSession
    {
        /// <summary>
        /// Gets or sets the id of the session.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets what the session navigates to.
        /// </summary>
        public NavigationRequest Request { get; set; }

        /// <summary>
        /// Gets or sets the route that the session follows, or null if the provider doesn't tell.
        /// </summary>
        public Route Route { get; set; }

        /// <summary>
        /// Gets or sets when the session started.
        /// </summary>
        public DateTimeOffset StartedDate { get; set; }
    }
}
