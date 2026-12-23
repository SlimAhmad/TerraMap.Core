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
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Services.Foundations.RouteLayers;
using TerraMap.Markers.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Orchestrations.Routes
{
    internal partial class RouteOrchestrationService : IRouteOrchestrationService
    {
        private readonly IRouteProgressService routeProgressService;
        private readonly IRouteLayerService routeLayerService;
        private readonly ILoggingBroker loggingBroker;

        public RouteOrchestrationService(
            IRouteProgressService routeProgressService,
            IRouteLayerService routeLayerService,
            ILoggingBroker loggingBroker)
        {
            this.routeProgressService = routeProgressService;
            this.routeLayerService = routeLayerService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            RouteProgress newRouteProgress =
                await this.routeProgressService.AddOrModifyRouteAsync(markerRoute, cancellationToken);

            List<MarkerAnnotation> routeMarkers =
                markers.Where(marker => marker.Id == markerRoute.MarkerId).ToList();

            List<RouteProgress> routeProgresses =
                await this.routeProgressService.ModifyRouteProgressesAsync(routeMarkers, cancellationToken);

            await this.routeLayerService.AddOrModifyRouteAsync(
                routeProgresses.FirstOrDefault(newRouteProgress),
                cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyRoutesAsync(
            List<MarkerAnnotation> markers,
            TimeSpan movementDuration,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<RouteProgress> routeProgresses =
                await this.routeProgressService.ModifyRouteProgressesAsync(markers, cancellationToken);

            foreach (RouteProgress routeProgress in routeProgresses)
            {
                await this.routeLayerService.ModifyRouteProgressAsync(
                    routeProgress,
                    movementDuration,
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
            await this.routeProgressService.RemoveRouteByMarkerIdAsync(markerId, cancellationToken);
            await this.routeLayerService.RemoveRouteByMarkerIdAsync(markerId, cancellationToken);
        },
        cancellationToken);
    }
}
