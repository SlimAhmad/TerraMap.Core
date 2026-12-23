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
using TerraMap.Rendering.Raster.Models.Renderers.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Acceptance
{
    public sealed partial class RasterMapRendererTests
    {
        private IStyledMapRenderer StyledMapRenderer => this.rasterMapRenderer;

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
                await this.rasterMapRenderer.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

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
            Coordinate actualCoordinate = await this.rasterMapRenderer.RetrieveCoordinateAsync(center, TestContext.Current.CancellationToken);
            actualCoordinate.Longitude.Should().BeApproximately(30, 0.001);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfStyleIsNotOfTilesAsync()
        {
            // given
            var mapStyle = new MapStyle();
            mapStyle.StyleUrl = "https://example.com/style.json";

            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RasterMapRendererValidationException>(setStyleTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfNoStyleHasTypeAsync()
        {
            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(MapStyleType.Custom, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RasterMapRendererValidationException>(setStyleTask.AsTask);
        }

        private async ValueTask SetStyleOfTilesAsync(string tileSourceId)
        {
            var mapStyle = new MapStyle();
            mapStyle.TileSourceId = tileSourceId;
            await StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);
        }
    }
}
