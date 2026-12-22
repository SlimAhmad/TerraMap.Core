// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Text.Json.Nodes;
using FluentAssertions;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Styles.Tests.Unit
{
    public partial class SourceDocumentTests
    {
        [Fact]
        public void ShouldCreateRasterTileSource()
        {
            // given
            SceneSource sceneSource = CreateTileSource(MapSourceType.RasterTiles);

            string expectedDocument =
                """
                {
                    "type": "raster",
                    "tiles": ["terramap://tiles/streets/{z}/{x}/{y}"],
                    "tileSize": 512,
                    "minzoom": 1,
                    "maxzoom": 14
                }
                """;

            // when
            string actualDocument = SourceDocument.Create(sceneSource);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Fact]
        public void ShouldCreateVectorTileSourceWithoutTileSize()
        {
            // given
            SceneSource sceneSource = CreateTileSource(MapSourceType.VectorTiles);

            string expectedDocument =
                """
                {
                    "type": "vector",
                    "tiles": ["terramap://tiles/streets/{z}/{x}/{y}"],
                    "minzoom": 1,
                    "maxzoom": 14
                }
                """;

            // when
            string actualDocument = SourceDocument.Create(sceneSource);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Fact]
        public void ShouldCreateFeatureSource()
        {
            // given
            SceneSource sceneSource = CreateFeatureSource(noClusterOptions);

            string expectedDocument =
                """{ "type": "geojson", "data": { "type": "FeatureCollection", "features": [] } }""";

            // when
            string actualDocument = SourceDocument.Create(sceneSource);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Fact]
        public void ShouldCreateFeatureSourceWithClusters()
        {
            // given
            var clusterOptions = new ClusterOptions
            {
                RadiusInPixels = 40,
                MaximumZoom = 12
            };

            SceneSource sceneSource = CreateFeatureSource(clusterOptions);

            string expectedDocument =
                """
                {
                    "type": "geojson",
                    "data": { "type": "FeatureCollection", "features": [] },
                    "cluster": true,
                    "clusterRadius": 40,
                    "clusterMaxZoom": 11
                }
                """;

            // when
            string actualDocument = SourceDocument.Create(sceneSource);

            // then
            AssertSameJson(actualDocument, expectedDocument);
        }

        [Fact]
        public void ShouldGetAttributionsAsTextWithoutExcludedSources()
        {
            // given
            string inputSources =
                """
                {
                    "streets": { "attribution": "<a href='https://example.com'>&copy; Streets</a>" },
                    "hills": { "type": "raster" },
                    "ours": { "attribution": "Ours" }
                }
                """;

            // when
            List<string> actualAttributions =
                SourceDocument.GetAttributions(inputSources, excludedSourceIds: ["ours"]);

            // then
            actualAttributions.Should().Equal("\u00a9 Streets");
        }

        private static readonly ClusterOptions noClusterOptions = null;

        private static SceneSource CreateTileSource(MapSourceType mapSourceType)
        {
            return new SceneSource
            {
                Source = new MapSource
                {
                    Id = "streets",
                    Type = mapSourceType
                },

                TileCapabilities = new TileCapabilities
                {
                    TileSize = 512,
                    MinimumZoom = 1,
                    MaximumZoom = 14
                }
            };
        }

        private static SceneSource CreateFeatureSource(ClusterOptions clusterOptions)
        {
            var sceneSource = new SceneSource();

            sceneSource.Source = new MapSource
            {
                Id = "vehicles",
                Type = MapSourceType.Features,
                Features = [],
                Clustering = clusterOptions
            };

            return sceneSource;
        }

        private static void AssertSameJson(string actualJson, string expectedJson)
        {
            bool isSame = JsonNode.DeepEquals(JsonNode.Parse(actualJson), JsonNode.Parse(expectedJson));
            isSame.Should().BeTrue(because: $"{actualJson} should be the same as {expectedJson}");
        }
    }
}
