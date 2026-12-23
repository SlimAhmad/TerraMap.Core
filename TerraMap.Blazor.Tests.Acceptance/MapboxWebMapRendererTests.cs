// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Blazor.Tests.Acceptance.Brokers.Browsers;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Tests.Acceptance
{
    /// <summary>
    /// The browser downloads Mapbox GL JS from Mapbox. The library only draws with a valid access token,
    /// so the tests that look at the map need the environment variable TERRAMAP_MAPBOX_TOKEN.
    /// </summary>
    public sealed class MapboxWebMapRendererTests : WebMapRendererTests
    {
        private const string InvalidAccessToken = "pk.invalid";

        private static readonly string accessToken =
            Environment.GetEnvironmentVariable("TERRAMAP_MAPBOX_TOKEN");

        public MapboxWebMapRendererTests(BrowserBroker browserBroker) : base(browserBroker)
        { }

        protected override string AttributionSelector => ".mapboxgl-ctrl-attrib-inner";

        [Fact]
        public async Task ShouldShowMapboxLogoAsync() =>
            await Assertions.Expect(this.page.Locator(".mapboxgl-ctrl-logo")).ToBeVisibleAsync();

        [Fact]
        public async Task ShouldThrowDependencyExceptionIfMapboxRefusesAccessTokenAsync()
        {
            // given
            var mapboxWebMapRendererConfiguration = new MapboxWebMapRendererConfiguration();
            mapboxWebMapRendererConfiguration.AccessToken = InvalidAccessToken;

            this.mapTestSession.Restart(jsRuntime =>
                new MapboxWebMapRenderer(mapboxWebMapRendererConfiguration, jsRuntime));

            // when
            await this.page.ReloadAsync();

            // then
            await Assert.ThrowsAsync<WebMapRendererDependencyException>(() =>
                this.mapTestSession.Start.Task.WaitAsync(
                    TimeSpan.FromSeconds(30),
                    TestContext.Current.CancellationToken));
        }

        [Theory]
        [InlineData(MapStyleType.Streets)]
        [InlineData(MapStyleType.Terrain)]
        [InlineData(MapStyleType.Satellite)]
        [InlineData(MapStyleType.SatelliteStreets)]
        [InlineData(MapStyleType.Light)]
        [InlineData(MapStyleType.Dark)]
        public async Task ShouldChangeToStylesOfMapboxAsync(MapStyleType mapStyleType)
        {
            RequireDrawing();

            // given
            await AddFeaturesAsync();
            var zonePoint = new ScreenPoint(X: 220, Y: 150);
            var stylePoint = new ScreenPoint(X: 5, Y: 5);
            await WaitForColorsAsync(SKColors.Red, zonePoint);
            SKColor emptyColor = await GetColorAsync(stylePoint);

            // when
            await StyledMapRenderer.SetStyleAsync(mapStyleType, TestContext.Current.CancellationToken);

            // then
            await WaitUntilAsync(async () => await GetColorAsync(stylePoint) != emptyColor);
            await WaitUntilAsync(async () => IsReddish(await GetColorAsync(zonePoint)));
        }

        [Fact]
        public async Task ShouldKeepStyleIfMapboxDoesNotHaveNewStyleAsync()
        {
            RequireDrawing();

            // given
            await AddFeaturesAsync();
            var missingMapStyle = new MapStyle();
            missingMapStyle.StyleUrl = "mapbox://styles/mapbox/terramap-does-not-exist";

            // when
            ValueTask setStyleTask =
                StyledMapRenderer.SetStyleAsync(missingMapStyle, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(setStyleTask.AsTask);
            await WaitForColorsAsync(SKColors.White, center);
        }

        protected override IWebMapRenderer CreateRenderer(
            Dictionary<string, ITerraMapClient> terraMapClients,
            IJSRuntime jsRuntime)
        {
            var mapboxWebMapRendererConfiguration = new MapboxWebMapRendererConfiguration
            {
                AccessToken = accessToken ?? InvalidAccessToken,
                StyleUrl = null,
                TerraMapClients = terraMapClients
            };

            return new MapboxWebMapRenderer(mapboxWebMapRendererConfiguration, jsRuntime);
        }

        protected override void RequireDrawing() =>
            Assert.SkipWhen(accessToken is null, reason: "Set TERRAMAP_MAPBOX_TOKEN to draw with Mapbox GL JS.");

        private async ValueTask<SKColor> GetColorAsync(ScreenPoint screenPoint)
        {
            using SKBitmap bitmap = SKBitmap.Decode(await this.page.ScreenshotAsync());

            return bitmap.GetPixel((int)screenPoint.X, (int)screenPoint.Y);
        }

        /// <summary>
        /// Some styles of Mapbox light the map, which changes the colors of the app a little.
        /// </summary>
        private static bool IsReddish(SKColor color) =>
            color.Red > 150 && color.Green < 100 && color.Blue < 100;

        private static async ValueTask WaitUntilAsync(Func<ValueTask<bool>> condition)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(20);
            bool isMet = await condition();

            while (isMet is false && DateTimeOffset.UtcNow < endDate)
            {
                await Task.Delay(millisecondsDelay: 50, TestContext.Current.CancellationToken);
                isMet = await condition();
            }

            isMet.Should().BeTrue();
        }
    }
}
