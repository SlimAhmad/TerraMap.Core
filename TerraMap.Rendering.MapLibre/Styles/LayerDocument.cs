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
            ["-color", "-opacity", "-halo-width", "-halo-blur", "-translate", "-translate-anchor"];

        internal static bool IsSupported(MapLayerType mapLayerType, string name) =>
            throw new System.NotImplementedException();

        internal static string Create(MapLayer mapLayer) =>
            throw new System.NotImplementedException();
    }
}
