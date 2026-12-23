// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers;

namespace TerraMap.Markers.Services.Foundations.MarkerLayers
{
    internal partial class MarkerLayerService : IMarkerLayerService
    {
        private readonly IMapBroker mapBroker;
        private readonly ILoggingBroker loggingBroker;

        public MarkerLayerService(IMapBroker mapBroker, ILoggingBroker loggingBroker)
        {
            this.mapBroker = mapBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<bool> RetrieveIsAnimatedAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.mapBroker.SelectIsAnimatedAsync();
        },
        cancellationToken);

        public ValueTask ModifyAllMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkers(markers);
            List<MapFeature> mapFeatures = markers.Select(CreateMapFeature).ToList();

            if (await this.mapBroker.SelectIsLayerCreatedAsync())
            {
                await this.mapBroker.UpdateLayerAsync(mapFeatures, cancellationToken);
            }
            else
            {
                await this.mapBroker.InsertLayerAsync(mapFeatures, cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask ModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkers(markers);
            List<MapFeature> mapFeatures = markers.Select(CreateMapFeature).ToList();

            if (await this.mapBroker.SelectIsLayerCreatedAsync())
            {
                await this.mapBroker.UpdateFeaturesAsync(mapFeatures, movementDuration, cancellationToken);
            }
            else
            {
                await this.mapBroker.InsertLayerAsync(mapFeatures, cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await this.mapBroker.SelectIsLayerCreatedAsync())
            {
                await this.mapBroker.DeleteFeatureByIdAsync(markerId, cancellationToken);
            }
        },
        cancellationToken);

        private static MapFeature CreateMapFeature(MarkerAnnotation marker)
        {
            return new MapFeature
            {
                Id = marker.Id,
                Geometry = marker.Coordinate,

                Properties = new Dictionary<string, object>
                {
                    [MarkerPropertyNames.Image] = marker.ImageId,
                    [MarkerPropertyNames.Rotation] = marker.Rotation ?? 0
                }
            };
        }
    }
}
