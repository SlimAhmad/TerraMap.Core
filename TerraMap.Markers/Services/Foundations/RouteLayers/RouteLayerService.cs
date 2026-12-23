// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteLayers
{
    internal partial class RouteLayerService : IRouteLayerService
    {
        private readonly IMapBroker mapBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public RouteLayerService(
            IMapBroker mapBroker,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.mapBroker = mapBroker;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddOrModifyRouteAsync(
            RouteProgress routeProgress,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteProgress(routeProgress);
            await this.mapBroker.InsertOrUpdateRouteAsync(routeProgress.Route, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyRouteProgressAsync(
            RouteProgress routeProgress,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteProgress(routeProgress);
            MarkerRoute markerRoute = routeProgress.Route;

            if (await this.mapBroker.SelectIsRouteCreatedAsync(markerRoute.MarkerId) is false)
            {
                return;
            }

            if (await this.mapBroker.SelectIsAnimatedAsync())
            {
                await this.mapBroker.UpdateRemainingRouteStartAsync(
                    markerRoute.MarkerId,
                    routeProgress.TravelledFraction,
                    movementDuration,
                    cancellationToken);
            }
            else
            {
                List<Coordinate> remainingCoordinates = await this.geometryBroker.GetRemainingCoordinatesAsync(
                    markerRoute.Coordinates,
                    routeProgress.TravelledFraction);

                await this.mapBroker.UpdateRemainingRouteAsync(
                    markerRoute.MarkerId,
                    remainingCoordinates,
                    cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkerId(markerId);

            if (await this.mapBroker.SelectIsRouteCreatedAsync(markerId))
            {
                await this.mapBroker.DeleteRouteByMarkerIdAsync(markerId, cancellationToken);
            }
        },
        cancellationToken);
    }
}
