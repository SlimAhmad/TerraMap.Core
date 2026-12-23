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
            Array.IndexOf(supportedNames[mapLayerType], name) >= 0;

        internal static bool IsValid(string name, object value)
        {
            return name switch
            {
                MapStyleProperties.IconAnchor => value is "center" or "bottom",
                MapStyleProperties.IconImage => value is string text && !string.IsNullOrWhiteSpace(text),
                _ when name.EndsWith("-color", StringComparison.Ordinal) => TryGetColor(value, out _),

                _ when name.EndsWith("-opacity", StringComparison.Ordinal) =>
                    TryGetNumber(value, out double opacity) && opacity is >= 0 and <= 1,

                _ => TryGetNumber(value, out double size) && size >= 0 && double.IsFinite(size)
            };
        }

        internal static MapLayer CreateFeatureLayer(MapLayer mapLayer, MapFeature mapFeature) =>
            mapLayer;

        internal static SKColor GetColor(
            MapLayer mapLayer,
            string colorName,
            string opacityName,
            SKColor defaultColor)
        {
            SKColor color = TryGetColor(GetValue(mapLayer, colorName), out SKColor styleColor)
                ? styleColor
                : defaultColor;

            double opacity = GetNumber(mapLayer, opacityName, defaultNumber: 1);

            return color.WithAlpha((byte)Math.Round(color.Alpha * opacity));
        }

        internal static double GetNumber(MapLayer mapLayer, string name, double defaultNumber) =>
            TryGetNumber(GetValue(mapLayer, name), out double number) ? number : defaultNumber;

        internal static string GetText(MapLayer mapLayer, string name) =>
            GetValue(mapLayer, name) as string;

        private static object GetValue(MapLayer mapLayer, string name)
        {
            object value = null;
            mapLayer.StyleProperties?.TryGetValue(name, out value);

            return value;
        }

        private static bool TryGetNumber(object value, out double number)
        {
            bool isNumber = value is double or float or decimal or int or long or short or byte;
            number = isNumber ? Convert.ToDouble(value, CultureInfo.InvariantCulture) : 0;

            return isNumber;
        }

        private static bool TryGetColor(object value, out SKColor color)
        {
            color = SKColor.Empty;

            if (value is not string text || text.Length is not (7 or 9) || text[0] != '#')
            {
                return false;
            }

            bool isColor = uint.TryParse(
                text.AsSpan(start: 1),
                NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture,
                out uint bits);

            bits = text.Length == 7 ? bits << 8 | 0xFF : bits;

            color = new SKColor(
                red: (byte)(bits >> 24),
                green: (byte)(bits >> 16),
                blue: (byte)(bits >> 8),
                alpha: (byte)bits);

            return isColor;
        }
    }
}
