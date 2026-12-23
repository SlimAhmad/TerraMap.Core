// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Brokers.Maps
{
    /// <summary>
    /// Draws a route as two lines: the whole route in the color of the travelled part, and the
    /// remaining part over it. So only the start of the upper line has to move. The coordinates of the
    /// remaining part must be on the map before the route is inserted, so the upper line comes first.
    /// </summary>
    internal partial class MapBroker
    {
        private readonly ConcurrentDictionary<string, bool> createdRoutes =
            new ConcurrentDictionary<string, bool>();

        public async ValueTask<bool> SelectIsRouteCreatedAsync(string markerId) =>
            this.createdRoutes.ContainsKey(markerId);

        public async ValueTask InsertOrUpdateRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default)
        {
            string markerId = markerRoute.MarkerId;

            await InsertOrUpdateLineLayerAsync(
                GetRemainingRouteId(markerId),
                markerRoute.RemainingColor,
                this.markerConfiguration.RouteLayerOrder + 1,
                markerRoute,
                cancellationToken);

            await UpdateLineAsync(GetRouteId(markerId), markerRoute.Coordinates, cancellationToken);

            await InsertOrUpdateLineLayerAsync(
                GetRouteId(markerId),
                markerRoute.TravelledColor,
                this.markerConfiguration.RouteLayerOrder,
                markerRoute,
                cancellationToken);

            this.createdRoutes[markerId] = true;
        }

        public ValueTask UpdateRemainingRouteAsync(
            string markerId,
            List<Coordinate> remainingCoordinates,
            CancellationToken cancellationToken = default)
        {
            return UpdateLineAsync(
                GetRemainingRouteId(markerId),
                remainingCoordinates,
                cancellationToken);
        }

        public ValueTask UpdateRemainingRouteStartAsync(
            string markerId,
            double travelledFraction,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default)
        {
            return ((IAnimatedMapRenderer)this.mapRenderer).TrimLineAsync(
                GetRemainingRouteId(markerId),
                GetRemainingRouteId(markerId),
                travelledFraction,
                movementDuration,
                cancellationToken);
        }

        public async ValueTask DeleteRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default)
        {
            await DeleteLineByIdAsync(GetRemainingRouteId(markerId), cancellationToken);
            await DeleteLineByIdAsync(GetRouteId(markerId), cancellationToken);
            this.createdRoutes.TryRemove(markerId, out _);
        }

        private ValueTask InsertOrUpdateLineLayerAsync(
            string lineId,
            string color,
            int order,
            MarkerRoute markerRoute,
            CancellationToken cancellationToken)
        {
            var mapLayer = new MapLayer
            {
                Id = lineId,
                SourceId = lineId,
                Type = MapLayerType.Line,
                IsVisible = true,
                Order = order,
                IsOnGround = markerRoute.IsOnGround,
                MaximumZoom = MaximumZoom,

                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.LineColor] = color,
                    [MapStyleProperties.LineWidth] = markerRoute.Width
                }
            };

            return this.mapRenderer.AddOrUpdateLayerAsync(mapLayer, cancellationToken);
        }

        private ValueTask UpdateLineAsync(
            string lineId,
            List<Coordinate> coordinates,
            CancellationToken cancellationToken)
        {
            var line = new LineString();
            line.Coordinates = coordinates;

            var mapSource = new MapSource
            {
                Id = lineId,
                Type = MapSourceType.Features,
                Features = [new MapFeature { Id = lineId, Geometry = line }]
            };

            return this.mapRenderer.AddOrUpdateSourceAsync(mapSource, cancellationToken);
        }

        private async ValueTask DeleteLineByIdAsync(string lineId, CancellationToken cancellationToken)
        {
            await this.mapRenderer.RemoveLayerByIdAsync(lineId, cancellationToken);
            await this.mapRenderer.RemoveSourceByIdAsync(lineId, cancellationToken);
        }

        private string GetRouteId(string markerId) =>
            $"{this.markerConfiguration.LayerId}-route-{markerId}";

        private string GetRemainingRouteId(string markerId) =>
            $"{GetRouteId(markerId)}-remaining";
    }
}
