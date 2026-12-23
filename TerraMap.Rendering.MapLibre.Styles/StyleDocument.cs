// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Net;
using System.Text.Json.Nodes;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes styles in the format of the MapLibre style specification.
    /// </summary>
    internal static class StyleDocument
    {
        /// <summary>
        /// Differs from the ids that an app uses, so that the app can also add a source of the same
        /// client to the map.
        /// </summary>
        private const string StyleSourceId = "terramap-style";

        /// <summary>
        /// Writes a style of raster tiles, or returns the style document that the app supplied.
        /// </summary>
        internal static string Create(SceneStyle sceneStyle)
        {
            return sceneStyle.Style.TileSourceId is null
                ? sceneStyle.Style.StyleJson
                : CreateTileStyle(sceneStyle.Style.TileSourceId, sceneStyle.TileCapabilities);
        }

        private static string CreateTileStyle(string tileSourceId, TileCapabilities tileCapabilities)
        {
            var sceneSource = new SceneSource
            {
                Source = new MapSource { Id = tileSourceId, Type = MapSourceType.RasterTiles },
                TileCapabilities = tileCapabilities
            };

            JsonNode source = JsonNode.Parse(SourceDocument.Create(sceneSource));

            if (tileCapabilities.Attribution is not null)
            {
                // MapLibre and Mapbox read the credit of a style as HTML.
                source["attribution"] = WebUtility.HtmlEncode(tileCapabilities.Attribution);
            }

            var layer = new JsonObject
            {
                ["id"] = StyleSourceId,
                ["type"] = "raster",
                ["source"] = StyleSourceId
            };

            var style = new JsonObject
            {
                ["version"] = 8,
                ["sources"] = new JsonObject { [StyleSourceId] = source },
                ["layers"] = new JsonArray(layer)
            };

            return style.ToJsonString();
        }
    }
}
