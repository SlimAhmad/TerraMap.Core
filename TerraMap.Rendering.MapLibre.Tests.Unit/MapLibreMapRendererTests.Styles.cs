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
using TerraMap.Rendering.MapLibre.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Tests.Unit
{
    public partial class MapLibreMapRendererTests
    {
        [Fact]
        public async Task ShouldHaveMapStylesOfConfigurationAsync()
        {
            // given
            var expectedMapStyles = new List<MapStyle> { new MapStyle() };
            var configuration = new MapLibreMapRendererConfiguration();
            configuration.MapStyles = expectedMapStyles;

            // when
            await using MapLibreMapRenderer mapLibreMapRenderer = new MapLibreMapRenderer(configuration);

            // then
            mapLibreMapRenderer.MapStyles.Should().BeSameAs(expectedMapStyles);
        }

        [Fact]
        public async Task ShouldHaveNoMapStylesIfConfigurationHasNoneAsync()
        {
            // given
            var configuration = new MapLibreMapRendererConfiguration();
            configuration.MapStyles = null;

            // when
            await using MapLibreMapRenderer mapLibreMapRenderer = new MapLibreMapRenderer(configuration);

            // then
            mapLibreMapRenderer.MapStyles.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldSetStyleAsync()
        {
            // given
            var mapStyle = new MapStyle();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapLibreMapRenderer mapLibreMapRenderer = CreateRenderer();

            // when
            await mapLibreMapRenderer.SetStyleAsync(mapStyle, cancellationToken);
            await mapLibreMapRenderer.SetStyleAsync(MapStyleType.Terrain, cancellationToken);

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
