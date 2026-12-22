// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.JSInterop;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Tests.Acceptance.Brokers.Browsers;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public sealed class MapLibreWebMapRendererTests : WebMapRendererTests
    {
        public MapLibreWebMapRendererTests(BrowserBroker browserBroker) : base(browserBroker)
        { }

        protected override string AttributionSelector => ".maplibregl-ctrl-attrib-inner";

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
