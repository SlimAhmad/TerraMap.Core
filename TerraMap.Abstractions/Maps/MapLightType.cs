// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Defines the time of day whose light falls on the map.
    /// </summary>
    public enum MapLightType
    {
        /// <summary>
        /// Shows the map in bright light.
        /// </summary>
        Day,

        /// <summary>
        /// Shows the map in the low light of the morning.
        /// </summary>
        Dawn,

        /// <summary>
        /// Shows the map in the low light of the evening.
        /// </summary>
        Dusk,

        /// <summary>
        /// Shows a dark map with lights in the buildings.
        /// </summary>
        Night
    }
}
