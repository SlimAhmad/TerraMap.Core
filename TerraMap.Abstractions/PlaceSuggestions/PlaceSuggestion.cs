// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.PlaceSuggestions
{
    /// <summary>
    /// Represents a place that a person may mean while they are still typing.
    /// </summary>
    /// <remarks>
    /// A suggestion usually has no coordinate. Ask the provider for its place once the person has
    /// chosen it.
    /// </remarks>
    public class PlaceSuggestion
    {
        /// <summary>
        /// Gets or sets what the provider knows the suggestion by.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the place or address.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets where the place is in words, for example its street and city, or null if it
        /// isn't known.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the kind of the place in the provider's words, or null if it isn't known.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets how far the place is from the center of the request, or null if it isn't
        /// known.
        /// </summary>
        public double? DistanceInMeters { get; set; }
    }
}
