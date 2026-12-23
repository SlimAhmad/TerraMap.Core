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
            await RunAsync(map => AddLayer(map, mapLayer, nextMapLayerId), cancellationToken);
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

        private void AddLayer(MapboxMap map, MapLayer mapLayer, string nextMapLayerId)
        {
            bool isGroundSlotSupported = map.StyleSlots.Contains(MapboxLayerDocument.GroundSlot);
            Value layer = ParseValue(MapboxLayerDocument.Create(mapLayer, isGroundSlotSupported));

            // Mapbox only orders layers within the same slot, and the ground lies below the rest anyway.
            bool isNextLayerInOtherSlot = isGroundSlotSupported
                && nextMapLayerId is not null
                && this.mapLayers[nextMapLayerId].IsOnGround != mapLayer.IsOnGround;

            var layerPosition = new LayerPosition(
                above: null,
                below: isNextLayerInOtherSlot ? null : nextMapLayerId,
                at: null);

            Check(map.AddStyleLayer(layer, layerPosition));
        }
    }
}
