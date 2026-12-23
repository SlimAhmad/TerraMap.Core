// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json.Nodes;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes style options with the names that the Standard styles of Mapbox use.
    /// </summary>
    internal static class MapboxStyleOptions
    {
        /// <summary>
        /// The id under which Mapbox adds a Standard style to the map.
        /// </summary>
        internal const string ImportId = "basemap";

        internal static JsonObject Create(MapStyleOptions mapStyleOptions)
        {
            return new JsonObject
            {
                ["lightPreset"] = mapStyleOptions.Light.ToString().ToLowerInvariant(),
                ["show3dObjects"] = mapStyleOptions.AreObjectsShown,
                ["show3dFacades"] = mapStyleOptions.AreFacadesShown,
                ["showHdRoads"] = mapStyleOptions.AreLanesShown
            };
        }
    }
}
