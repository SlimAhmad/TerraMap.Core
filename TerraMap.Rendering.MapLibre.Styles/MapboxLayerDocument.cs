// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json.Nodes;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes layers with the additions of Mapbox to the MapLibre style specification.
    /// </summary>
    internal static class MapboxLayerDocument
    {
        /// <summary>
        /// The place in a Standard style that is above the roads and below everything in 3D.
        /// </summary>
        internal const string GroundSlot = "middle";

        internal static string Create(MapLayer mapLayer, bool isGroundSlotSupported)
        {
            JsonObject layer = JsonNode.Parse(LayerDocument.Create(mapLayer)).AsObject();
            JsonObject paint = layer["paint"].AsObject();

            // The light of the map would otherwise darken the colors of the app at night.
            foreach (string name in GetEmissiveStrengthNames(mapLayer.Type))
            {
                paint.TryAdd(name, 1);
            }

            if (mapLayer.IsOnGround && isGroundSlotSupported)
            {
                layer["slot"] = GroundSlot;
            }

            return layer.ToJsonString();
        }

        private static string[] GetEmissiveStrengthNames(MapLayerType mapLayerType)
        {
            return mapLayerType is MapLayerType.Symbol
                ? ["icon-emissive-strength", "text-emissive-strength"]
                : [$"{mapLayerType.ToString().ToLowerInvariant()}-emissive-strength"];
        }
    }
}
