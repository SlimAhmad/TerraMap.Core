// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.JSInterop;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit
{
    public partial class WebMapRendererTests
    {
        [Fact]
        public async Task ShouldHaveMapStylesOfConfigurationAsync()
        {
            // given
            var expectedMapStyles = new List<MapStyle> { new MapStyle() };
            var configuration = new MapLibreWebMapRendererConfiguration();
            configuration.MapStyles = expectedMapStyles;

            // when
            await using WebMapRenderer webMapRenderer = new MapLibreWebMapRenderer(configuration, new Mock<IJSRuntime>().Object);

            // then
            webMapRenderer.MapStyles.Should().BeSameAs(expectedMapStyles);
        }

        [Fact]
        public async Task ShouldHaveNoMapStylesIfConfigurationHasNoneAsync()
        {
            // given
            var configuration = new MapLibreWebMapRendererConfiguration();
            configuration.MapStyles = null;

            // when
            await using WebMapRenderer webMapRenderer = new MapLibreWebMapRenderer(configuration, new Mock<IJSRuntime>().Object);

            // then
            webMapRenderer.MapStyles.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldSetStyleAsync()
        {
            // given
            var mapStyle = new MapStyle();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using WebMapRenderer webMapRenderer = CreateRenderer();

            // when
            await webMapRenderer.SetStyleAsync(mapStyle, cancellationToken);
            await webMapRenderer.SetStyleAsync(MapStyleType.Terrain, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleAsync(mapStyle, cancellationToken),
                    Times.Once);

            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleByTypeAsync(MapStyleType.Terrain, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldSetStyleOptionsOfMapboxAsync()
        {
            // given
            var mapStyleOptions = new MapStyleOptions();
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            await using var webMapRenderer = new MapboxWebMapRenderer(this.mapOrchestrationServiceMock.Object);

            // when
            await webMapRenderer.SetStyleOptionsAsync(mapStyleOptions, cancellationToken);

            // then
            this.mapOrchestrationServiceMock.Verify(service =>
                service.ModifyStyleOptionsAsync(mapStyleOptions, cancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldHaveStylesOfMapboxByDefaultAsync()
        {
            // given
            var configuration = new MapboxWebMapRendererConfiguration();
            configuration.AccessToken = "pk." + Guid.NewGuid();

            // when
            await using WebMapRenderer webMapRenderer =
                new MapboxWebMapRenderer(configuration, new Mock<IJSRuntime>().Object);

            // then
            webMapRenderer.MapStyles.Should().Contain(style => style.Type == MapStyleType.Terrain);
        }
    }
}
