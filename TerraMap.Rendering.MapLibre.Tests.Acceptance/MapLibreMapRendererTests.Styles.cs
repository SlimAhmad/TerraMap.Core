// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Models.Renderers.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Acceptance
{
    public sealed partial class MapLibreMapRendererTests
    {
        private IStyledMapRenderer StyledMapRenderer => this.mapLibreMapRenderer;

        [Fact]
        public async Task ShouldChangeStyleBelowPartsOfAppAsync()
        {
            // given
            var corner = new ScreenPoint(X: 5, Y: 5);
            await AddFeaturesAsync();

            // when
            await SetStyleOfTilesAsync(FirstSourceId);
            await WaitForColorsAsync(firstColor, corner);
            await SetStyleOfTilesAsync(SecondSourceId);

            // then
            await WaitForColorsAsync(secondColor, corner);
            await WaitForColorsAsync(SKColors.White, center);
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 220, Y: 150));

            List<string> attributions =
                await this.mapLibreMapRenderer.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

            attributions.Should().Equal("© OpenStreetMap contributors");
        }

        [Fact]
        public async Task ShouldKeepCameraWhenStyleChangesAsync()
        {
            // given
            await SetCameraAsync(longitude: 30);

            // when
            await SetStyleOfTilesAsync(FirstSourceId);

            // then
            Coordinate actualCoordinate = await this.mapLibreMapRenderer.RetrieveCoordinateAsync(center, TestContext.Current.CancellationToken);
            actualCoordinate.Longitude.Should().BeApproximately(30, 0.001);
        }

        [Fact]
        public async Task ShouldKeepStyleIfNewStyleIsRejectedAsync()
        {
            // given
            await AddFeaturesAsync();
            await SetStyleOfTilesAsync(FirstSourceId);
            var invalidMapStyle = new MapStyle();
            invalidMapStyle.StyleJson = "This is no style.";

            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(invalidMapStyle, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MapLibreMapRendererValidationException>(setStyleTask.AsTask);
            await WaitForColorsAsync(firstColor, new ScreenPoint(X: 5, Y: 5));
            await WaitForColorsAsync(SKColors.White, center);
        }

        [Fact]
        public async Task ShouldChangeToStyleDocumentAsync()
        {
            // given
            await AddFeaturesAsync();
            var mapStyle = new MapStyle();

            mapStyle.StyleJson = """
                {
                    "version": 8,
                    "sources": {},
                    "layers": [
                        { "id": "background", "type": "background", "paint": { "background-color": "#0000FF" } }
                    ]
                }
                """;

            // when
            await StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(secondColor, new ScreenPoint(X: 5, Y: 5));
            await WaitForColorsAsync(SKColors.White, center);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfNoStyleHasTypeAsync()
        {
            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(MapStyleType.Custom, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MapLibreMapRendererValidationException>(setStyleTask.AsTask);
        }

        private async ValueTask SetStyleOfTilesAsync(string tileSourceId)
        {
            var mapStyle = new MapStyle();
            mapStyle.TileSourceId = tileSourceId;
            await StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);
        }
    }
}
