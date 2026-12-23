// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker
    {
        private readonly ConcurrentDictionary<string, MapLayer> mapLayers =
            new ConcurrentDictionary<string, MapLayer>();

        public async ValueTask InsertLayerAsync(
            MapLayer mapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken = default)
        {
            await this.map.InvokeVoidAsync(
                "insertLayer",
                cancellationToken,
                CreateLayerDocument(mapLayer),
                nextMapLayerId);

            this.mapLayers[mapLayer.Id] = mapLayer;
        }

        // The page knows the style, so it takes the place on the ground away if the style has none.
        private string CreateLayerDocument(MapLayer mapLayer)
        {
            return this.webMapConfiguration.AccessToken is null
                ? LayerDocument.Create(mapLayer)
                : MapboxLayerDocument.Create(mapLayer, isGroundSlotSupported: true);
        }

        public async ValueTask<List<MapLayer>> SelectAllLayersAsync() =>
            this.mapLayers.Values.ToList();

        public async ValueTask DeleteLayerByIdAsync(
            string mapLayerId,
            CancellationToken cancellationToken = default)
        {
            await this.map.InvokeVoidAsync("deleteLayer", cancellationToken, mapLayerId);
            this.mapLayers.TryRemove(mapLayerId, out _);
        }
    }
}
