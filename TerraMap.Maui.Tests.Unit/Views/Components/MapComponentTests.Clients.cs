// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Maui.Views.Components;
using TerraMap.Rendering.Raster;

namespace TerraMap.Maui.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        [Fact]
        public void ShouldCreateRendererForClient()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.TileProvider = CreateTileProvider();
            var terraMapClient = new TerraMapClient(terraMapConfiguration);
            var mapComponent = new MapComponent();

            // when
            mapComponent.TerraMapClient = terraMapClient;

            // then
            mapComponent.Renderer.Should().BeOfType<RasterMapRenderer>();
            mapComponent.MapViewService.Should().NotBeNull();
            mapComponent.MapSourceId.Should().NotBeNull();
        }

        [Fact]
        public void ShouldReplaceRendererWhenClientChanges()
        {
            // given
            var mapComponent = new MapComponent();
            mapComponent.TerraMapClient = new TerraMapClient(new TerraMapConfiguration());
            IMapRenderer replacedRenderer = mapComponent.Renderer;

            // when
            mapComponent.TerraMapClient = new TerraMapClient(new TerraMapConfiguration());
            IMapRenderer newRenderer = mapComponent.Renderer;
            mapComponent.TerraMapClient = null;

            // then
            newRenderer.Should().NotBeNull();
            newRenderer.Should().NotBeSameAs(replacedRenderer);
            mapComponent.Renderer.Should().BeNull();
            mapComponent.MapViewService.Should().BeNull();
            mapComponent.MapSourceId.Should().BeNull();
        }

        private static ITileProvider CreateTileProvider()
        {
            var tileProviderMock = new Mock<ITileProvider>();
            tileProviderMock.Setup(provider => provider.Name).Returns("Test");

            tileProviderMock.Setup(provider => provider.Capabilities)
                .Returns(new TileCapabilities { MaximumZoom = 19, TileSize = 256, Attribution = "© Test" });

            return tileProviderMock.Object;
        }
    }
}
