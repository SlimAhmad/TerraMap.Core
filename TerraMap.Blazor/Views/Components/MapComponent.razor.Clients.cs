// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Views;

namespace TerraMap.Blazor.Views.Components
{
    public partial class MapComponent
    {
        private const string ClientSourceId = "terramap-client";
        private ITerraMapClient shownTerraMapClient;
        private MapLibreWebMapRenderer clientRenderer;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        /// <summary>
        /// Disposes the renderer, if the component created it.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);

            if (this.clientRenderer is not null)
            {
                await this.clientRenderer.DisposeAsync();
            }
        }

        private async ValueTask ShowClientAsync()
        {
            if (TerraMapClient == this.shownTerraMapClient)
            {
                return;
            }

            MapLibreWebMapRenderer replacedRenderer = this.clientRenderer;
            this.shownTerraMapClient = TerraMapClient;
            this.clientRenderer = CreateRenderer(TerraMapClient);
            MapViewService = TerraMapClient?.CreateMapViewService();
            MapSourceId = TerraMapClient is null ? null : ClientSourceId;
            Renderer = this.clientRenderer;

            if (replacedRenderer is not null)
            {
                await replacedRenderer.DisposeAsync();
            }
        }

        private MapLibreWebMapRenderer CreateRenderer(ITerraMapClient terraMapClient)
        {
            if (terraMapClient is null)
            {
                return null;
            }

            var mapLibreWebMapRendererConfiguration = new MapLibreWebMapRendererConfiguration();
            mapLibreWebMapRendererConfiguration.TerraMapClients[ClientSourceId] = terraMapClient;

            return new MapLibreWebMapRenderer(mapLibreWebMapRendererConfiguration, JSRuntime);
        }
    }
}
