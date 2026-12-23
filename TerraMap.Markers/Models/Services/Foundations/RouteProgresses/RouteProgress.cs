// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Models.Services.Foundations.RouteProgresses
{
    internal class RouteProgress
    {
        public MarkerRoute Route { get; set; }
        public double TravelledDistanceInMeters { get; set; }

        /// <summary>
        /// Gets or sets the travelled part of the route, from 0 to 1.
        /// </summary>
        public double TravelledFraction { get; set; }
    }
}
