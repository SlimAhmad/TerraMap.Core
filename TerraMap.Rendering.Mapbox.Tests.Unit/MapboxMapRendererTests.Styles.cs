// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace TerraMap.Rendering.Mapbox.Tests.Unit
{
    public partial class MapboxMapRendererTests
    {
        [Fact]
        public async Task ShouldHaveMapStylesOfConfigurationAsync()
        {
            // given
            var expectedMapStyles = new List<MapStyle> { new MapStyle() };
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = "pk." + Guid.NewGuid();
            configuration.MapStyles = expectedMapStyles;

            // when
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer(configuration);

            // then
            mapboxMapRenderer.MapStyles.Should().BeSameAs(expectedMapStyles);
        }

        [Fact]
        public async Task ShouldHaveNoMapStylesIfConfigurationHasNoneAsync()
        {
            // given
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = "pk." + Guid.NewGuid();
            configuration.MapStyles = null;

            // when
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer(configuration);

            // then
            mapboxMapRenderer.MapStyles.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldSetStyleAsync()
        {
            // given
            var mapStyle = new MapStyle();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            // when
            await mapboxMapRenderer.SetStyleAsync(mapStyle, cancellationToken);
            await mapboxMapRenderer.SetStyleAsync(MapStyleType.Terrain, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleAsync(mapStyle, cancellationToken),
                    Times.Once);

            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleByTypeAsync(MapStyleType.Terrain, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldSetStyleOptionsAsync()
        {
            // given
            var mapStyleOptions = new MapStyleOptions();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using MapboxMapRenderer mapboxMapRenderer = CreateRenderer();

            // when
            await mapboxMapRenderer.SetStyleOptionsAsync(mapStyleOptions, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleOptionsAsync(mapStyleOptions, cancellationToken),
                    Times.Once);
        }
    }
}
