// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.PlaceSuggestions
{
    /// <summary>
    /// Represents what to ask a place suggestion provider for.
    /// </summary>
    public class PlaceSuggestionRequest
    {
        /// <summary>
        /// Gets or sets the text that the person has typed so far.
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets where to look first, or null for anywhere.
        /// </summary>
        public Coordinate Center { get; set; }

        /// <summary>
        /// Gets or sets the area that suggested places must be in, or null for the whole world.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }

        /// <summary>
        /// Gets or sets the language of the suggestions, for example "en", or null for the provider's
        /// default.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets how many suggestions to return at most.
        /// </summary>
        public int MaximumResultCount { get; set; } = 5;
    }
}
