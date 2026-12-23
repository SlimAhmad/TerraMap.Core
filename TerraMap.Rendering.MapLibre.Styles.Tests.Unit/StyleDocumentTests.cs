// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json.Nodes;
using FluentAssertions;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Styles.Tests.Unit
{
    public class StyleDocumentTests
    {
        [Fact]
        public void ShouldCreateStyleOfRasterTiles()
        {
            // given
            var tileCapabilities = new TileCapabilities
            {
                MinimumZoom = 1,
                MaximumZoom = 17,
                TileSize = 256,
                Attribution = "© Maps & <Friends>"
            };

            SceneStyle sceneStyle = CreateTileStyle(tileSourceId: "topo map", tileCapabilities);

            JsonNode expectedStyle = JsonNode.Parse("""
                {
                    "version": 8,
                    "sources": {
                        "terramap-style": {
                            "type": "raster",
                            "tiles": ["terramap://tiles/topo%20map/{z}/{x}/{y}"],
                            "minzoom": 1,
                            "maxzoom": 17,
                            "tileSize": 256,
                            "attribution": "&#169; Maps &amp; &lt;Friends&gt;"
                        }
                    },
                    "layers": [
                        { "id": "terramap-style", "type": "raster", "source": "terramap-style" }
                    ]
                }
                """);

            // when
            string style = StyleDocument.Create(sceneStyle);

            // then
            JsonNode.DeepEquals(JsonNode.Parse(style), expectedStyle).Should().BeTrue(because: style);
        }

        [Fact]
        public void ShouldCreateStyleWithoutAttributionIfTilesNeedNone()
        {
            // given
            SceneStyle sceneStyle = CreateTileStyle(tileSourceId: "tiles", new TileCapabilities());

            // when
            string style = StyleDocument.Create(sceneStyle);

            // then
            style.Should().NotContain("attribution");
        }

        [Fact]
        public void ShouldKeepStyleOfApp()
        {
            // given
            var sceneStyle = new SceneStyle();
            sceneStyle.Style = new MapStyle();
            sceneStyle.Style.StyleJson = """{"version":8}""";

            // when
            string style = StyleDocument.Create(sceneStyle);

            // then
            style.Should().Be(sceneStyle.Style.StyleJson);
        }

        private static SceneStyle CreateTileStyle(string tileSourceId, TileCapabilities tileCapabilities)
        {
            var mapStyle = new MapStyle();
            mapStyle.TileSourceId = tileSourceId;

            return new SceneStyle
            {
                Style = mapStyle,
                TileCapabilities = tileCapabilities
            };
        }
    }
}
