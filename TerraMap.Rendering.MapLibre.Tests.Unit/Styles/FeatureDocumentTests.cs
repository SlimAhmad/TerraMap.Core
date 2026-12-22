// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Text.Json.Nodes;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Styles
{
    public partial class FeatureDocumentTests
    {
        [Fact]
        public void ShouldCreateFeatureCollection()
        {
            // given
            var mapFeature = new MapFeature
            {
                Id = "vehicle-1",
                Geometry = CreateCoordinate(latitude: 6.5, longitude: 3.4),

                Properties = new Dictionary<string, object>
                {
                    ["name"] = "Van",
                    ["speed"] = 42
                }
            };

            string expectedDocument =
                """
                {
                    "type": "FeatureCollection",
                    "features": [
                        {
                            "type": "Feature",
                            "properties": { "name": "Van", "speed": 42, "terramap:id": "vehicle-1" },
                            "geometry": { "type": "Point", "coordinates": [3.4, 6.5] }
                        }
                    ]
                }
                """;

            // when
            string actualDocument = FeatureDocument.Create([mapFeature]);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Theory]
        [MemberData(nameof(Geometries))]
        public void ShouldCreateGeometryWithClosedRings(IGeometry geometry, string expectedGeometry)
        {
            // given
            var mapFeature = new MapFeature
            {
                Id = "zone-1",
                Geometry = geometry
            };

            // when
            string actualDocument = FeatureDocument.Create([mapFeature]);

            // then
            string actualGeometry = JsonNode.Parse(actualDocument)["features"][0]["geometry"].ToJsonString();
            AssertSameJson(actualGeometry, expectedGeometry);
        }

        [Theory]
        [InlineData("""{ "id": 7, "properties": { "terramap:id": "vehicle-1" } }""", "vehicle-1")]
        [InlineData("""{ "id": 7, "properties": { } }""", "7")]
        [InlineData("""{ "properties": { "cluster": true } }""", null)]
        public void ShouldGetFeatureId(string inputFeature, string expectedFeatureId)
        {
            // given . when
            string actualFeatureId = FeatureDocument.GetFeatureId(inputFeature);

            // then
            actualFeatureId.Should().Be(expectedFeatureId);
        }

        public static TheoryData<IGeometry, string> Geometries()
        {
            List<Coordinate> openRing =
            [
                CreateCoordinate(latitude: 0, longitude: 0),
                CreateCoordinate(latitude: 0, longitude: 2),
                CreateCoordinate(latitude: 1, longitude: 2)
            ];

            List<Coordinate> closedRing = [.. openRing, openRing[0]];

            var polygon = new Polygon
            {
                OuterRing = openRing,
                Holes = [closedRing]
            };

            string ring = "[[0, 0], [2, 0], [2, 1], [0, 0]]";

            return new TheoryData<IGeometry, string>
            {
                {
                    new LineString { Coordinates = openRing },
                    """{ "type": "LineString", "coordinates": [[0, 0], [2, 0], [2, 1]] }"""
                },
                {
                    polygon,
                    $$"""{ "type": "Polygon", "coordinates": [{{ring}}, {{ring}}] }"""
                },
                {
                    new MultiPolygon { Polygons = [polygon] },
                    $$"""{ "type": "MultiPolygon", "coordinates": [[{{ring}}, {{ring}}]] }"""
                }
            };
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude)
        {
            return new Coordinate
            {
                Latitude = latitude,
                Longitude = longitude
            };
        }

        private static void AssertSameJson(string actualJson, string expectedJson)
        {
            bool isSame = JsonNode.DeepEquals(JsonNode.Parse(actualJson), JsonNode.Parse(expectedJson));
            isSame.Should().BeTrue(because: $"{actualJson} should be the same as {expectedJson}");
        }
    }
}
