// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Microsoft.Playwright;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers.Exceptions;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests
    {
        protected IStyledMapRenderer StyledMapRenderer => (IStyledMapRenderer)this.webMapRenderer;

        [Fact]
        public async Task ShouldChangeStyleBelowPartsOfAppAsync()
        {
            RequireDrawing();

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

            await Assertions.Expect(this.page.Locator(AttributionSelector))
                .ToContainTextAsync("© OpenStreetMap contributors");
        }

        [Fact]
        public async Task ShouldChangePartsOfAppAfterStyleChangeAsync()
        {
            RequireDrawing();

            // given
            await AddFeaturesAsync();

            await this.webMapRenderer.AddOrUpdateImageAsync(
                new MapImage { Id = "pin", Content = CreateImage(secondColor, size: 32), PixelRatio = 1 },
                TestContext.Current.CancellationToken);

            await SetStyleOfTilesAsync(FirstSourceId);
            await WaitForColorsAsync(SKColors.White, center);

            // when
            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "pins",
                    FeatureSourceId,
                    MapLayerType.Symbol,
                    order: 3,
                    (MapStyleProperties.IconImage, "pin")),
                TestContext.Current.CancellationToken);

            await WaitForColorsAsync(secondColor, center);

            await this.webMapRenderer.RemoveFeaturesByIdsAsync(
                FeatureSourceId,
                ["marker"],
                TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(SKColors.Red, center);
        }

        [Fact]
        public async Task ShouldKeepStyleIfNewStyleIsRejectedAsync()
        {
            RequireDrawing();

            // given
            await AddFeaturesAsync();
            await SetStyleOfTilesAsync(FirstSourceId);
            var invalidMapStyle = new MapStyle();
            invalidMapStyle.StyleJson = "This is no style.";

            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(invalidMapStyle, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(setStyleTask.AsTask);
            await WaitForColorsAsync(firstColor, new ScreenPoint(X: 5, Y: 5));
            await WaitForColorsAsync(SKColors.White, center);
        }

        [Fact]
        public async Task ShouldChangeToStyleDocumentAsync()
        {
            RequireDrawing();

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
            await Assert.ThrowsAsync<WebMapRendererValidationException>(setStyleTask.AsTask);
        }

        private async ValueTask SetStyleOfTilesAsync(string tileSourceId)
        {
            var mapStyle = new MapStyle();
            mapStyle.TileSourceId = tileSourceId;
            await StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);
        }
    }
}
