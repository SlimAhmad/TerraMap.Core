// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents a look of the map that the user can choose. Set exactly one of
    /// <see cref="StyleUrl"/>, <see cref="StyleJson"/> and <see cref="TileSourceId"/>.
    /// </summary>
    public class MapStyle
    {
        /// <summary>
        /// Gets or sets the id, unique within the styles of the renderer.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name to show to the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets what the style shows best.
        /// </summary>
        public MapStyleType Type { get; set; }

        /// <summary>
        /// Gets or sets the address of a style in the MapLibre or Mapbox format.
        /// </summary>
        public string StyleUrl { get; set; }

        /// <summary>
        /// Gets or sets a style in the MapLibre or Mapbox format.
        /// </summary>
        public string StyleJson { get; set; }

        /// <summary>
        /// Gets or sets the id of the client, among the clients that supply tiles to the renderer,
        /// whose raster tiles are the whole style.
        /// </summary>
        public string TileSourceId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether <see cref="MapStyleOptions"/> change the style, for
        /// example to show a menu for them. The renderer doesn't read this value.
        /// </summary>
        public bool IsAdjustable { get; set; }
    }
}
