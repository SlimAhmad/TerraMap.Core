// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.Raster.Geometries;

namespace TerraMap.Rendering.Raster.Tests.Unit.Geometries
{
    public partial class LayerStyleTests
    {
        [Theory]
        [InlineData(MapLayerType.Raster, MapStyleProperties.RasterOpacity, true)]
        [InlineData(MapLayerType.Fill, MapStyleProperties.FillColor, true)]
        [InlineData(MapLayerType.Line, MapStyleProperties.LineWidth, true)]
        [InlineData(MapLayerType.Circle, MapStyleProperties.CircleRadius, true)]
        [InlineData(MapLayerType.Symbol, MapStyleProperties.IconImage, true)]
        [InlineData(MapLayerType.Symbol, "text-field", false)]
        [InlineData(MapLayerType.Line, MapStyleProperties.FillColor, false)]
        public void ShouldKnowWhichStylesLayerSupports(MapLayerType mapLayerType, string name, bool expectedIsSupported)
        {
            // when
            bool actualIsSupported = LayerStyle.IsSupported(mapLayerType, name);

            // then
            actualIsSupported.Should().Be(expectedIsSupported);
        }

        [Theory]
        [InlineData(MapStyleProperties.FillColor, "#12aBcD", true)]
        [InlineData(MapStyleProperties.FillColor, "#12ABCD80", true)]
        [InlineData(MapStyleProperties.FillColor, "12ABCD", false)]
        [InlineData(MapStyleProperties.FillColor, "#12ABCG", false)]
        [InlineData(MapStyleProperties.FillColor, null, false)]
        [InlineData(MapStyleProperties.LineOpacity, 0.5, true)]
        [InlineData(MapStyleProperties.LineOpacity, 1.1, false)]
        [InlineData(MapStyleProperties.LineWidth, 3, true)]
        [InlineData(MapStyleProperties.LineWidth, -1, false)]
        [InlineData(MapStyleProperties.LineWidth, "3", false)]
        [InlineData(MapStyleProperties.LineWidth, double.NaN, false)]
        [InlineData(MapStyleProperties.IconAnchor, "bottom", true)]
        [InlineData(MapStyleProperties.IconAnchor, "left", false)]
        [InlineData(MapStyleProperties.IconImage, "pin", true)]
        [InlineData(MapStyleProperties.IconImage, " ", false)]
        [InlineData(MapStyleProperties.IconRotation, -45, true)]
        [InlineData(MapStyleProperties.IconRotation, double.NaN, false)]
        [InlineData(MapStyleProperties.IconRotationAlignment, "map", true)]
        [InlineData(MapStyleProperties.IconRotationAlignment, "viewport", true)]
        [InlineData(MapStyleProperties.IconRotationAlignment, "north", false)]
        public void ShouldValidateStyleValue(string name, object value, bool expectedIsValid)
        {
            // when
            bool actualIsValid = LayerStyle.IsValid(name, value);

            // then
            actualIsValid.Should().Be(expectedIsValid);
        }

        [Theory]
        [InlineData("rotation", true)]
        [InlineData(" ", false)]
        [InlineData(null, false)]
        public void ShouldValidateValueThatFeatureSets(string propertyName, bool expectedIsValid)
        {
            // given
            var featurePropertyValue = new FeaturePropertyValue();
            featurePropertyValue.PropertyName = propertyName;

            // when
            bool actualIsValid = LayerStyle.IsValid(MapStyleProperties.IconRotation, featurePropertyValue);

            // then
            actualIsValid.Should().Be(expectedIsValid);
        }

        [Fact]
        public void ShouldTakeStyleFromFeature()
        {
            // given
            var iconImage = new FeaturePropertyValue();
            iconImage.PropertyName = "image";
            var iconRotation = new FeaturePropertyValue();
            iconRotation.PropertyName = "rotation";
            var iconSize = new FeaturePropertyValue();
            iconSize.PropertyName = "size";

            MapLayer mapLayer = CreateMapLayer(
                (MapStyleProperties.IconImage, iconImage),
                (MapStyleProperties.IconOpacity, 0.5),
                (MapStyleProperties.IconRotation, iconRotation),
                (MapStyleProperties.IconSize, iconSize));

            var mapFeature = new MapFeature
            {
                Properties = new Dictionary<string, object>
                {
                    ["image"] = "car",
                    ["rotation"] = -1,
                    ["size"] = -1
                }
            };

            // when
            MapLayer actualMapLayer = LayerStyle.CreateFeatureLayer(mapLayer, mapFeature);

            // then
            LayerStyle.GetText(actualMapLayer, MapStyleProperties.IconImage).Should().Be("car");
            LayerStyle.GetNumber(actualMapLayer, MapStyleProperties.IconOpacity, defaultNumber: 1).Should().Be(0.5);
            LayerStyle.GetNumber(actualMapLayer, MapStyleProperties.IconRotation, defaultNumber: 0).Should().Be(-1);
            LayerStyle.GetNumber(actualMapLayer, MapStyleProperties.IconSize, defaultNumber: 1).Should().Be(1);
        }

        [Fact]
        public void ShouldCombineColorWithOpacity()
        {
            // given
            MapLayer mapLayer = CreateMapLayer(
                (MapStyleProperties.FillColor, "#10203080"),
                (MapStyleProperties.FillOpacity, 0.5));

            // when
            SKColor actualColor = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.FillColor,
                MapStyleProperties.FillOpacity,
                defaultColor: SKColors.Black);

            // then
            actualColor.Should().Be(new SKColor(red: 0x10, green: 0x20, blue: 0x30, alpha: 0x40));
        }

        [Fact]
        public void ShouldUseDefaultsWhenStyleIsMissing()
        {
            // given
            var mapLayer = new MapLayer();

            // when
            SKColor actualColor = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.LineColor,
                MapStyleProperties.LineOpacity,
                defaultColor: SKColors.Red);

            double actualNumber = LayerStyle.GetNumber(mapLayer, MapStyleProperties.LineWidth, defaultNumber: 7);
            string actualText = LayerStyle.GetText(mapLayer, MapStyleProperties.IconImage);

            // then
            actualColor.Should().Be(SKColors.Red);
            actualNumber.Should().Be(7);
            actualText.Should().BeNull();
        }

        private static MapLayer CreateMapLayer(params (string Name, object Value)[] styles)
        {
            var mapLayer = new MapLayer();
            mapLayer.StyleProperties = styles.ToDictionary(style => style.Name, style => style.Value);

            return mapLayer;
        }
    }
}
