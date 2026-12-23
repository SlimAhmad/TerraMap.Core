// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Abstractions.Places
{
    /// <summary>
    /// Represents what to ask a place provider for.
    /// </summary>
    public class PlaceRequest
    {
        /// <summary>
        /// Gets or sets the text to look for, for example a name or a kind of place.
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets where to look first, or null for anywhere.
        /// </summary>
        public Coordinate Center { get; set; }

        /// <summary>
        /// Gets or sets the area that places must be in, or null for the whole world.
        /// </summary>
        public CoordinateBounds Bounds { get; set; }

        /// <summary>
        /// Gets or sets the language of the results, for example "en", or null for the provider's
        /// default.
        /// </summary>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets how many results to return at most.
        /// </summary>
        public int MaximumResultCount { get; set; } = 5;
    }
}
