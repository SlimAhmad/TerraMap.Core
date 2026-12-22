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

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker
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
                LayerDocument.Create(mapLayer),
                nextMapLayerId);

            this.mapLayers[mapLayer.Id] = mapLayer;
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
