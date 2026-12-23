// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers;

namespace TerraMap.Markers.Brokers.Maps
{
    internal partial class MapBroker : IMapBroker
    {
        private const double MaximumZoom = 30;
        private readonly IMapRenderer mapRenderer;
        private readonly MarkerConfiguration markerConfiguration;
        private bool isLayerCreated;

        public MapBroker(IMapRenderer mapRenderer, MarkerConfiguration markerConfiguration)
        {
            this.mapRenderer = mapRenderer;
            this.markerConfiguration = markerConfiguration;
        }

        public async ValueTask<bool> SelectIsAnimatedAsync() =>
            this.mapRenderer is IAnimatedMapRenderer;

        public async ValueTask<bool> SelectIsLayerCreatedAsync() =>
            this.isLayerCreated;

        public async ValueTask InsertLayerAsync(
            List<MapFeature> mapFeatures,
            CancellationToken cancellationToken = default)
        {
            await UpdateLayerAsync(mapFeatures, cancellationToken);
            await this.mapRenderer.AddOrUpdateLayerAsync(CreateMapLayer(), cancellationToken);
            this.isLayerCreated = true;
        }

        public async ValueTask UpdateLayerAsync(
            List<MapFeature> mapFeatures,
            CancellationToken cancellationToken = default)
        {
            var mapSource = new MapSource
            {
                Id = this.markerConfiguration.LayerId,
                Type = MapSourceType.Features,
                Features = mapFeatures
            };

            await this.mapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
        }

        public async ValueTask UpdateFeaturesAsync(
            List<MapFeature> mapFeatures,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default)
        {
            var featureTransition = new FeatureTransition
            {
                Duration = movementDuration,
                RotationPropertyName = MarkerPropertyNames.Rotation
            };

            await ((IAnimatedMapRenderer)this.mapRenderer).MoveFeaturesAsync(
                this.markerConfiguration.LayerId,
                mapFeatures,
                featureTransition,
                cancellationToken);
        }

        public async ValueTask DeleteFeatureByIdAsync(
            string mapFeatureId,
            CancellationToken cancellationToken = default)
        {
            await ((IAnimatedMapRenderer)this.mapRenderer).RemoveFeaturesByIdsAsync(
                this.markerConfiguration.LayerId,
                [mapFeatureId],
                cancellationToken);
        }

        private MapLayer CreateMapLayer()
        {
            return new MapLayer
            {
                Id = this.markerConfiguration.LayerId,
                SourceId = this.markerConfiguration.LayerId,
                Type = MapLayerType.Symbol,
                IsVisible = true,
                Order = this.markerConfiguration.LayerOrder,
                MaximumZoom = MaximumZoom,
                IsHitTestable = true,

                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.IconImage] =
                        new FeaturePropertyValue { PropertyName = MarkerPropertyNames.Image },

                    [MapStyleProperties.IconRotation] =
                        new FeaturePropertyValue { PropertyName = MarkerPropertyNames.Rotation },

                    [MapStyleProperties.IconRotationAlignment] = "map"
                }
            };
        }
    }
}
