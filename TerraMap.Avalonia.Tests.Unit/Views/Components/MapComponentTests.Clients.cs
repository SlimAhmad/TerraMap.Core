// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia.Headless.XUnit;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Avalonia.Views.Components;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Rendering.Raster;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public partial class MapComponentTests
    {
        [AvaloniaFact]
        public void ShouldCreateRendererForClient()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.TileProvider = CreateTileProvider();
            var terraMapClient = new TerraMapClient(terraMapConfiguration);
            var mapComponent = new MapComponent();

            // when
            mapComponent.TerraMapClient = terraMapClient;
            ShowWindow(mapComponent);

            // then
            mapComponent.Renderer.Should().BeOfType<RasterMapRenderer>();
            mapComponent.MapViewService.Should().NotBeNull();
            mapComponent.MapSourceId.Should().NotBeNull();
            mapComponent.State.Should().Be(ComponentState.Content);
        }

        [AvaloniaFact]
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
