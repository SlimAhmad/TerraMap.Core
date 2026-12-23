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
    public partial class LayerDocumentTests
    {
        [Fact]
        public void ShouldCreateLayerWithPaintAndLayout()
        {
            // given
            var mapLayer = new MapLayer
            {
                Id = "roads",
                SourceId = "streets",
                SourceLayer = "transport",
                Type = MapLayerType.Line,
                IsVisible = true,
                MinimumZoom = 5,
                MaximumZoom = 30,

                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.LineColor] = "#FF000080",
                    [MapStyleProperties.LineWidth] = 3,
                    ["line-cap"] = "round"
                }
            };

            string expectedDocument =
                """
                {
                    "id": "roads",
                    "type": "line",
                    "source": "streets",
                    "minzoom": 4,
                    "maxzoom": 24,
                    "layout": { "visibility": "visible", "line-cap": "round" },
                    "paint": { "line-color": "rgba(255, 0, 0, 0.502)", "line-width": 3 },
                    "source-layer": "transport"
                }
                """;

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Fact]
        public void ShouldCreateLayerThatTakesValuesFromFeatures()
        {
            // given
            var iconRotation = new FeaturePropertyValue();
            iconRotation.PropertyName = "rotation";

            var mapLayer = new MapLayer
            {
                Id = "vehicles",
                SourceId = "vehicles",
                Type = MapLayerType.Symbol,
                IsVisible = true,
                MaximumZoom = 22,

                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.IconRotation] = iconRotation,
                    [MapStyleProperties.IconRotationAlignment] = "map"
                }
            };

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            JsonNode layout = JsonNode.Parse(actualDocument)["layout"];
            layout["icon-rotate"].ToJsonString().Should().Be("""["get","rotation"]""");
            layout["icon-rotation-alignment"].ToString().Should().Be("map");
        }

        [Fact]
        public void ShouldCreateHiddenSymbolLayer()
        {
            // given
            var mapLayer = new MapLayer
            {
                Id = "labels",
                SourceId = "vehicles",
                Type = MapLayerType.Symbol,
                IsVisible = false,
                MaximumZoom = 30,

                StyleProperties = new Dictionary<string, object>
                {
                    ["text-field"] = "Van",
                    ["text-color"] = "#00FF00"
                }
            };

            string expectedDocument =
                """
                {
                    "id": "labels",
                    "type": "symbol",
                    "source": "vehicles",
                    "minzoom": 0,
                    "maxzoom": 24,
                    "layout": { "visibility": "none", "icon-allow-overlap": true, "text-field": "Van" },
                    "paint": { "text-color": "#00FF00" },
                    "filter": ["in", ["geometry-type"], ["literal", ["Point", "MultiPoint"]]]
                }
                """;

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Theory]
        [InlineData(MapLayerType.Fill, "Polygon")]
        [InlineData(MapLayerType.Line, "LineString")]
        [InlineData(MapLayerType.Circle, "Point")]
        [InlineData(MapLayerType.Symbol, "Point")]
        public void ShouldDrawOnlyMatchingGeometriesOfFeatures(
            MapLayerType mapLayerType,
            string geometryType)
        {
            // given
            var mapLayer = new MapLayer
            {
                Id = "shapes",
                SourceId = "features",
                Type = mapLayerType
            };

            string expectedFilter =
                $"""["in", ["geometry-type"], ["literal", ["{geometryType}", "Multi{geometryType}"]]]""";

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            AssertSameJson(JsonNode.Parse(actualDocument)["filter"]?.ToJsonString() ?? "null", expectedFilter);
        }

        [Fact]
        public void ShouldNotFilterRasterLayer()
        {
            // given
            var mapLayer = new MapLayer
            {
                Id = "tiles",
                SourceId = "streets",
                Type = MapLayerType.Raster
            };

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            JsonNode.Parse(actualDocument)["filter"].Should().BeNull();
        }

        [Fact]
        public void ShouldShowLayerAtItsMaximumZoom()
        {
            // given
            var mapLayer = new MapLayer
            {
                Id = "roads",
                SourceId = "streets",
                MaximumZoom = 10
            };

            // when
            string actualDocument = LayerDocument.Create(mapLayer);

            // then
            JsonNode.Parse(actualDocument)["maxzoom"].GetValue<double>().Should().BeGreaterThan(9);
        }

        [Theory]
        [InlineData(MapLayerType.Line, "line-dasharray", true)]
        [InlineData(MapLayerType.Line, "fill-color", false)]
        [InlineData(MapLayerType.Symbol, "text-field", true)]
        [InlineData(MapLayerType.Symbol, "icon-image", true)]
        [InlineData(MapLayerType.Raster, "raster-opacity", true)]
        public void ShouldSupportStylePropertiesOfLayerType(
            MapLayerType mapLayerType,
            string name,
            bool expectedIsSupported)
        {
            // given . when
            bool actualIsSupported = LayerDocument.IsSupported(mapLayerType, name);

            // then
            actualIsSupported.Should().Be(expectedIsSupported);
        }

        private static void AssertSameJson(string actualJson, string expectedJson)
        {
            bool isSame = JsonNode.DeepEquals(JsonNode.Parse(actualJson), JsonNode.Parse(expectedJson));
            isSame.Should().BeTrue(because: $"{actualJson} should be the same as {expectedJson}");
        }
    }
}
