// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;

namespace TerraMap.Samples.Avalonia.Models.Trips
{
    /// <summary>
    /// A place to start from or to go to.
    /// </summary>
    public class TripPlace
    {
        public string Name { get; set; }
        public string Detail { get; set; }
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the suggestion that knows where the place is, or null if the coordinate is known.
        /// </summary>
        public PlaceSuggestion Suggestion { get; set; }
    }
}
