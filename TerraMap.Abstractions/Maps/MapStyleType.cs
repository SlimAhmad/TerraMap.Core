// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Defines what a map style shows best, so that an app can ask for a kind of map without knowing
    /// the styles of the provider.
    /// </summary>
    public enum MapStyleType
    {
        /// <summary>
        /// Shows roads and places.
        /// </summary>
        Streets,

        /// <summary>
        /// Shows the shape of the land, such as hills, contour lines and paths.
        /// </summary>
        Terrain,

        /// <summary>
        /// Shows photos taken from above.
        /// </summary>
        Satellite,

        /// <summary>
        /// Shows photos taken from above, with roads and names over them.
        /// </summary>
        SatelliteStreets,

        /// <summary>
        /// Shows a quiet light map that lets the data of the app stand out.
        /// </summary>
        Light,

        /// <summary>
        /// Shows a quiet dark map, for example at night.
        /// </summary>
        Dark,

        /// <summary>
        /// Shows something that none of the other types describes.
        /// </summary>
        Custom
    }
}
