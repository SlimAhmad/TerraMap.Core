// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.RouteProgresses;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteProgresses
{
    internal partial class RouteProgressService : IRouteProgressService
    {
        private readonly IRouteProgressBroker routeProgressBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public RouteProgressService(
            IRouteProgressBroker routeProgressBroker,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.routeProgressBroker = routeProgressBroker;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteProgress> AddOrModifyRouteAsync(
            MarkerRoute markerRoute,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<List<RouteProgress>> ModifyRouteProgressesAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
