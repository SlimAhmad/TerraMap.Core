// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes layers in the format of the MapLibre style specification.
    /// </summary>
    internal static class LayerDocument
    {
        private const double MaximumNativeZoom = 24;

        /// <summary>
        /// MapLibre hides a layer at its highest zoom level, and TerraMap still shows it there.
        /// </summary>
        private const double ZoomTolerance = 0.001;

        private static readonly Dictionary<MapLayerType, string[]> prefixes =
            new Dictionary<MapLayerType, string[]>
            {
                [MapLayerType.Raster] = ["raster-"],
                [MapLayerType.Fill] = ["fill-"],
                [MapLayerType.Line] = ["line-"],
                [MapLayerType.Circle] = ["circle-"],
                [MapLayerType.Symbol] = ["icon-", "text-", "symbol-"]
            };

        /// <summary>
        /// A source of features can mix geometries. MapLibre would also fill lines and put symbols on
        /// polygons, and the other renderers draw each geometry only in the layers made for it.
        /// </summary>
        private static readonly Dictionary<MapLayerType, string> geometryTypes =
            new Dictionary<MapLayerType, string>
            {
                [MapLayerType.Fill] = "Polygon",
                [MapLayerType.Line] = "LineString",
                [MapLayerType.Circle] = "Point",
                [MapLayerType.Symbol] = "Point"
            };

        private static readonly HashSet<string> layoutNames =
        [
            "fill-sort-key",
            "circle-sort-key",
            "line-cap",
            "line-join",
            "line-miter-limit",
            "line-round-limit",
            "line-sort-key"
        ];

        private static readonly string[] symbolPaintSuffixes =
        [
            "-color",
            "-opacity",
            "-halo-width",
            "-halo-blur",
            "-translate",
            "-translate-anchor",
            "-emissive-strength"
        ];

        internal static bool IsSupported(MapLayerType mapLayerType, string name) =>
            Array.Exists(prefixes[mapLayerType], prefix => name.StartsWith(prefix, StringComparison.Ordinal));

        internal static string Create(MapLayer mapLayer)
        {
            var paint = new JsonObject();
            var layout = new JsonObject { ["visibility"] = mapLayer.IsVisible ? "visible" : "none" };

            if (mapLayer.Type is MapLayerType.Symbol)
            {
                layout["icon-allow-overlap"] = true;
            }

            foreach ((string name, object value) in mapLayer.StyleProperties ?? [])
            {
                JsonObject target = IsLayout(mapLayer.Type, name) ? layout : paint;
                target[name] = CreateValue(value);
            }

            var layer = new JsonObject
            {
                ["id"] = mapLayer.Id,
                ["type"] = mapLayer.Type.ToString().ToLowerInvariant(),
                ["source"] = mapLayer.SourceId,
                ["minzoom"] = GetNativeZoom(mapLayer.MinimumZoom),
                ["maxzoom"] = GetNativeZoom(mapLayer.MaximumZoom + ZoomTolerance),
                ["layout"] = layout,
                ["paint"] = paint
            };

            if (mapLayer.SourceLayer is not null)
            {
                layer["source-layer"] = mapLayer.SourceLayer;
            }
            else if (geometryTypes.TryGetValue(mapLayer.Type, out string geometryType))
            {
                layer["filter"] = CreateGeometryFilter(geometryType);
            }

            return layer.ToJsonString();
        }

        private static JsonArray CreateGeometryFilter(string geometryType)
        {
            return new JsonArray(
                "in",
                new JsonArray("geometry-type"),
                new JsonArray("literal", new JsonArray(geometryType, $"Multi{geometryType}")));
        }

        private static double GetNativeZoom(double zoom) =>
            Math.Clamp(ZoomScale.ToNative(zoom), min: 0, max: MaximumNativeZoom);

        private static bool IsLayout(MapLayerType mapLayerType, string name)
        {
            return layoutNames.Contains(name)
                || (mapLayerType is MapLayerType.Symbol
                    && Array.Exists(symbolPaintSuffixes, suffix =>
                        name.EndsWith(suffix, StringComparison.Ordinal)) is false);
        }

        private static JsonNode CreateValue(object value)
        {
            return value switch
            {
                string { Length: 9 } color when color[0] == '#' => CreateColor(color),
                FeaturePropertyValue { PropertyName: var propertyName } => new JsonArray("get", propertyName),
                _ => JsonSerializer.SerializeToNode(value)
            };
        }

        private static JsonNode CreateColor(string color)
        {
            byte[] parts = Convert.FromHexString(color.AsSpan(start: 1));

            return FormattableString.Invariant(
                $"rgba({parts[0]}, {parts[1]}, {parts[2]}, {parts[3] / 255.0:0.####})");
        }
    }
}
