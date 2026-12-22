// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.Playwright;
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
    }
}
