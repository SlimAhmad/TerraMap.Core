// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes and reads sources in the format of the MapLibre style specification.
    /// </summary>
    internal static partial class SourceDocument
    {
        internal static string Create(SceneSource sceneSource)
        {
            JsonObject source = sceneSource.Source.Type is MapSourceType.Features
                ? CreateFeatureSource(sceneSource.Source)
                : CreateTileSource(sceneSource.Source, sceneSource.TileCapabilities);

            return source.ToJsonString();
        }

        internal static List<string> GetAttributions(string sources, IEnumerable<string> excludedSourceIds)
        {
            return JsonNode.Parse(sources).AsObject()
                .Where(source => excludedSourceIds.Contains(source.Key) is false)
                    .Select(source => GetText(source.Value["attribution"]?.GetValue<string>()))
                        .Where(attribution => attribution.Length > 0)
                            .ToList();
        }

        private static JsonObject CreateTileSource(MapSource mapSource, TileCapabilities tileCapabilities)
        {
            var source = new JsonObject
            {
                ["type"] = mapSource.Type is MapSourceType.RasterTiles ? "raster" : "vector",
                ["tiles"] = new JsonArray(TileAddress.CreateTemplate(mapSource.Id)),
                ["minzoom"] = tileCapabilities.MinimumZoom,
                ["maxzoom"] = tileCapabilities.MaximumZoom
            };

            if (mapSource.Type is MapSourceType.RasterTiles)
            {
                source["tileSize"] = tileCapabilities.TileSize;
            }

            return source;
        }

        private static JsonObject CreateFeatureSource(MapSource mapSource)
        {
            var source = new JsonObject
            {
                ["type"] = "geojson",
                ["data"] = JsonNode.Parse(FeatureDocument.Create(mapSource.Features))
            };

            if (mapSource.Clustering is not null)
            {
                source["cluster"] = true;
                source["clusterRadius"] = mapSource.Clustering.RadiusInPixels;
                source["clusterMaxZoom"] = ZoomScale.ToNative(mapSource.Clustering.MaximumZoom);
            }

            return source;
        }

        private static string GetText(string attribution) =>
            WebUtility.HtmlDecode(TagExpression().Replace(attribution ?? string.Empty, string.Empty)).Trim();

        [GeneratedRegex("<[^>]*>")]
        private static partial Regex TagExpression();
    }
}
