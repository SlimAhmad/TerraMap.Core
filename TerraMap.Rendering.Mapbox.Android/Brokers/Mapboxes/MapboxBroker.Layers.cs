// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Maps;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        private readonly ConcurrentDictionary<string, MapLayer> mapLayers =
            new ConcurrentDictionary<string, MapLayer>();

        public async ValueTask InsertLayerAsync(
            MapLayer mapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken = default)
        {
            Value layer = ParseValue(LayerDocument.Create(mapLayer));
            var layerPosition = new LayerPosition(above: null, below: nextMapLayerId, at: null);
            await RunAsync(map => Check(map.AddStyleLayer(layer, layerPosition)), cancellationToken);
            this.mapLayers[mapLayer.Id] = mapLayer;
        }

        public async ValueTask<List<MapLayer>> SelectAllLayersAsync() =>
            this.mapLayers.Values.ToList();

        public async ValueTask DeleteLayerByIdAsync(
            string mapLayerId,
            CancellationToken cancellationToken = default)
        {
            await RunAsync(map => Check(map.RemoveStyleLayer(mapLayerId)), cancellationToken);
            this.mapLayers.TryRemove(mapLayerId, out _);
        }
    }
}
