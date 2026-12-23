// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Text.Json.Nodes;
using FluentAssertions;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Styles.Tests.Unit
{
    public class MapboxLayerDocumentTests
    {
        [Theory]
        [InlineData(MapLayerType.Raster, "raster-emissive-strength")]
        [InlineData(MapLayerType.Fill, "fill-emissive-strength")]
        [InlineData(MapLayerType.Line, "line-emissive-strength")]
        [InlineData(MapLayerType.Circle, "circle-emissive-strength")]
        [InlineData(MapLayerType.Symbol, "icon-emissive-strength")]
        [InlineData(MapLayerType.Symbol, "text-emissive-strength")]
        public void ShouldKeepColorsInEveryLight(MapLayerType mapLayerType, string expectedName)
        {
            // given
            MapLayer mapLayer = CreateMapLayer(mapLayerType);

            // when
            JsonNode actualLayer = CreateLayer(mapLayer, isGroundSlotSupported: true);

            // then
            actualLayer["paint"][expectedName].GetValue<int>().Should().Be(1);
        }

        [Theory]
        [InlineData(MapLayerType.Line, "line-emissive-strength")]
        [InlineData(MapLayerType.Symbol, "icon-emissive-strength")]
        public void ShouldKeepEmissiveStrengthOfApp(MapLayerType mapLayerType, string name)
        {
            // given
            MapLayer mapLayer = CreateMapLayer(mapLayerType);
            mapLayer.StyleProperties = new Dictionary<string, object> { [name] = 0.5 };

            // when
            JsonNode actualLayer = CreateLayer(mapLayer, isGroundSlotSupported: true);

            // then
            actualLayer["paint"][name].GetValue<double>().Should().Be(0.5);
        }

        [Theory]
        [InlineData(true, true, "middle")]
        [InlineData(true, false, null)]
        [InlineData(false, true, null)]
        public void ShouldPutLayerOnGroundOnlyIfStyleHasPlaceForIt(
            bool isOnGround,
            bool isGroundSlotSupported,
            string expectedSlot)
        {
            // given
            MapLayer mapLayer = CreateMapLayer(MapLayerType.Line);
            mapLayer.IsOnGround = isOnGround;

            // when
            JsonNode actualLayer = CreateLayer(mapLayer, isGroundSlotSupported);

            // then
            actualLayer["slot"]?.GetValue<string>().Should().Be(expectedSlot);
        }

        private static JsonNode CreateLayer(MapLayer mapLayer, bool isGroundSlotSupported) =>
            JsonNode.Parse(MapboxLayerDocument.Create(mapLayer, isGroundSlotSupported));

        private static MapLayer CreateMapLayer(MapLayerType mapLayerType)
        {
            return new MapLayer
            {
                Id = "layer",
                SourceId = "source",
                Type = mapLayerType,
                IsVisible = true,
                MaximumZoom = 22
            };
        }
    }
}
