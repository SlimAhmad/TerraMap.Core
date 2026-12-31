// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Views;

namespace TerraMap.Avalonia.Views.Components
{
    public partial class MapComponent
    {
        private const string ClientSourceId = "terramap-client";
        private RasterMapRenderer clientRenderer;

        private async void ShowClient(ITerraMapClient terraMapClient)
        {
            IAsyncDisposable replacedRenderer = this.clientRenderer;
            this.clientRenderer = CreateRenderer(terraMapClient);
            MapViewService = terraMapClient?.CreateMapViewService();
            MapSourceId = terraMapClient is null ? null : ClientSourceId;
            Renderer = this.clientRenderer;

            if (replacedRenderer is not null)
            {
                await replacedRenderer.DisposeAsync();
            }
        }

        private static RasterMapRenderer CreateRenderer(ITerraMapClient terraMapClient)
        {
            if (terraMapClient is null)
            {
                return null;
            }

            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.TerraMapClients[ClientSourceId] = terraMapClient;

            return new RasterMapRenderer(rasterMapRendererConfiguration);
        }
    }
}
