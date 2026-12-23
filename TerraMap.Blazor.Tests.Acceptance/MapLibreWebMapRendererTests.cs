// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Blazor.Tests.Acceptance.Brokers.Browsers;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public sealed class MapLibreWebMapRendererTests : WebMapRendererTests
    {
        public MapLibreWebMapRendererTests(BrowserBroker browserBroker) : base(browserBroker)
        { }

        protected override string AttributionSelector => ".maplibregl-ctrl-attrib-inner";

        [Fact]
        public async Task ShouldThrowValidationExceptionIfStyleIsOfMapboxAsync()
        {
            // given
            var mapStyle = new MapStyle();
            mapStyle.StyleUrl = "mapbox://styles/mapbox/outdoors-v12";

            // when
            ValueTask setStyleTask = StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(setStyleTask.AsTask);
        }

        protected override IWebMapRenderer CreateRenderer(
            Dictionary<string, ITerraMapClient> terraMapClients,
            IJSRuntime jsRuntime)
        {
            var mapLibreWebMapRendererConfiguration = new MapLibreWebMapRendererConfiguration();
            mapLibreWebMapRendererConfiguration.TerraMapClients = terraMapClients;

            return new MapLibreWebMapRenderer(mapLibreWebMapRendererConfiguration, jsRuntime);
        }
    }
}
