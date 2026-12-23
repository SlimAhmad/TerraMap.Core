// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.Logging;

namespace TerraMap.Markers.Models.Configurations
{
    /// <summary>
    /// Represents how a <see cref="TerraMap.Markers.Clients.Markers.MarkerClient"/> shows its markers.
    /// </summary>
    public class MarkerConfiguration
    {
        /// <summary>
        /// Gets or sets the id of the source and of the layer that hold the markers. Taps on a marker
        /// come with this id as the layer id. Every client on one map needs its own.
        /// </summary>
        public string LayerId { get; set; } = "markers";

        /// <summary>
        /// Gets or sets the order of the layer. Layers with a higher order are drawn on top.
        /// </summary>
        public int LayerOrder { get; set; } = 1000;

        /// <summary>
        /// Gets or sets the order of the lines of routes. They lie below the markers.
        /// </summary>
        public int RouteLayerOrder { get; set; } = 900;

        /// <summary>
        /// Gets or sets how long a marker takes to reach its new position. The time between two
        /// positions of a vehicle keeps it moving all the time. Zero moves markers at once.
        /// </summary>
        public TimeSpan MovementDuration { get; set; } = TimeSpan.FromSeconds(1);

        /// <summary>
        /// Gets or sets how often a second a moving marker is drawn. A renderer that moves markers
        /// by itself, such as the one for Blazor, doesn't use it. Values from 1 to 120 work.
        /// </summary>
        public int FramesPerSecond { get; set; } = 30;

        /// <summary>
        /// Gets or sets the factory of the loggers that receive errors, or null.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
