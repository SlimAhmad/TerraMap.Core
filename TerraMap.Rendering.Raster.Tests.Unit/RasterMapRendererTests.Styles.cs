// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit
{
    public partial class RasterMapRendererTests
    {
        [Fact]
        public async Task ShouldHaveMapStylesOfConfigurationAsync()
        {
            // given
            var expectedMapStyles = new List<MapStyle> { new MapStyle() };
            var configuration = new RasterMapRendererConfiguration();
            configuration.MapStyles = expectedMapStyles;

            // when
            await using RasterMapRenderer rasterMapRenderer = new RasterMapRenderer(configuration);

            // then
            rasterMapRenderer.MapStyles.Should().BeSameAs(expectedMapStyles);
        }

        [Fact]
        public async Task ShouldHaveNoMapStylesIfConfigurationHasNoneAsync()
        {
            // given
            var configuration = new RasterMapRendererConfiguration();
            configuration.MapStyles = null;

            // when
            await using RasterMapRenderer rasterMapRenderer = new RasterMapRenderer(configuration);

            // then
            rasterMapRenderer.MapStyles.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldSetStyleAsync()
        {
            // given
            var mapStyle = new MapStyle();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using RasterMapRenderer rasterMapRenderer = CreateRenderer();

            // when
            await rasterMapRenderer.SetStyleAsync(mapStyle, cancellationToken);
            await rasterMapRenderer.SetStyleAsync(MapStyleType.Terrain, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleAsync(mapStyle, cancellationToken),
                    Times.Once);

            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleByTypeAsync(MapStyleType.Terrain, cancellationToken),
                    Times.Once);
        }
    }
}
