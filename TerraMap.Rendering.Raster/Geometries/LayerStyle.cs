// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using SkiaSharp;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class LayerStyle
    {
        private static readonly Dictionary<MapLayerType, string[]> supportedNames =
            new Dictionary<MapLayerType, string[]>
            {
                [MapLayerType.Raster] = [MapStyleProperties.RasterOpacity],

                [MapLayerType.Fill] =
                [
                    MapStyleProperties.FillColor,
                    MapStyleProperties.FillOpacity,
                    MapStyleProperties.FillOutlineColor
                ],

                [MapLayerType.Line] =
                [
                    MapStyleProperties.LineColor,
                    MapStyleProperties.LineOpacity,
                    MapStyleProperties.LineWidth
                ],

                [MapLayerType.Circle] =
                [
                    MapStyleProperties.CircleColor,
                    MapStyleProperties.CircleOpacity,
                    MapStyleProperties.CircleRadius,
                    MapStyleProperties.CircleStrokeColor,
                    MapStyleProperties.CircleStrokeWidth
                ],

                [MapLayerType.Symbol] =
                [
                    MapStyleProperties.IconAnchor,
                    MapStyleProperties.IconImage,
                    MapStyleProperties.IconOpacity,
                    MapStyleProperties.IconSize
                ]
            };

        internal static bool IsSupported(MapLayerType mapLayerType, string name) =>
            throw new System.NotImplementedException();

        internal static bool IsValid(string name, object value) =>
            throw new System.NotImplementedException();

        internal static SKColor GetColor(
            MapLayer mapLayer,
            string colorName,
            string opacityName,
            SKColor defaultColor) =>
            throw new System.NotImplementedException();

        internal static double GetNumber(MapLayer mapLayer, string name, double defaultNumber) =>
            throw new System.NotImplementedException();

        internal static string GetText(MapLayer mapLayer, string name) =>
            throw new System.NotImplementedException();
    }
}
