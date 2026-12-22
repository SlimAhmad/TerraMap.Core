// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Styles
{
    public partial class TileAddressTests
    {
        [Fact]
        public void ShouldCreateTemplateWithEscapedSourceId()
        {
            // given
            string inputSourceId = "my tiles/1";

            // when
            string actualTemplate = TileAddress.CreateTemplate(inputSourceId);

            // then
            actualTemplate.Should().Be("terramap://tiles/my%20tiles%2F1/{z}/{x}/{y}");
        }

        [Fact]
        public void ShouldParseAddressOfTile()
        {
            // given
            string inputAddress = "terramap://tiles/my%20tiles%2F1/7/65/63";

            // when
            SceneTileRequest actualSceneTileRequest = TileAddress.Parse(inputAddress);

            // then
            actualSceneTileRequest.SourceId.Should().Be("my tiles/1");
            actualSceneTileRequest.TileCoordinate.Zoom.Should().Be(7);
            actualSceneTileRequest.TileCoordinate.X.Should().Be(65);
            actualSceneTileRequest.TileCoordinate.Y.Should().Be(63);
        }
    }
}
