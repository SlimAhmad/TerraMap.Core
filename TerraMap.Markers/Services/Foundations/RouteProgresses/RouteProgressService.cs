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
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.RouteProgresses;
using TerraMap.Markers.Geometries;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteProgresses
{
    internal partial class RouteProgressService : IRouteProgressService
    {
        /// <summary>
        /// A vehicle drives less than this between two positions. It keeps the progress on the right
        /// part of a route that uses the same road twice.
        /// </summary>
        private const double SearchDistanceInMeters = 500;

        /// <summary>
        /// Positions of phones are often some meters beside the road. A vehicle that is farther away
        /// has left its route, and its progress waits until it comes back.
        /// </summary>
        private const double MaximumDeviationInMeters = 50;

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
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteOnAddOrModify(markerRoute);
            var routeProgress = new RouteProgress();
            routeProgress.Route = CopyRoute(markerRoute);
            await this.routeProgressBroker.InsertOrUpdateRouteProgressAsync(routeProgress);

            return routeProgress;
        },
        cancellationToken);

        public ValueTask<List<RouteProgress>> ModifyRouteProgressesAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkers(markers);
            var routeProgresses = new List<RouteProgress>();

            foreach (MarkerAnnotation marker in markers)
            {
                RouteProgress maybeRouteProgress =
                    await this.routeProgressBroker.SelectRouteProgressByMarkerIdAsync(marker.Id);

                if (maybeRouteProgress is null)
                {
                    continue;
                }

                RouteProgress routeProgress = await ContinueRouteProgressAsync(maybeRouteProgress, marker);

                if (routeProgress.TravelledDistanceInMeters > maybeRouteProgress.TravelledDistanceInMeters)
                {
                    await this.routeProgressBroker.InsertOrUpdateRouteProgressAsync(routeProgress);
                    routeProgresses.Add(routeProgress);
                }
            }

            return routeProgresses;
        },
        cancellationToken);

        public ValueTask RemoveRouteByMarkerIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkerId(markerId);
            await this.routeProgressBroker.DeleteRouteProgressByMarkerIdAsync(markerId);
        },
        cancellationToken);

        private async ValueTask<RouteProgress> ContinueRouteProgressAsync(
            RouteProgress routeProgress,
            MarkerAnnotation marker)
        {
            List<Coordinate> coordinates = routeProgress.Route.Coordinates;
            double travelledDistance = routeProgress.TravelledDistanceInMeters;
            double length = await this.geometryBroker.GetRouteLengthInMetersAsync(coordinates);

            RoutePosition routePosition = await this.geometryBroker.GetRoutePositionAsync(
                coordinates,
                marker.Coordinate,
                travelledDistance,
                travelledDistance + SearchDistanceInMeters);

            if (routePosition.DeviationInMeters > MaximumDeviationInMeters)
            {
                routePosition = await this.geometryBroker.GetRoutePositionAsync(
                    coordinates,
                    marker.Coordinate,
                    travelledDistance,
                    length);
            }

            if (routePosition.DeviationInMeters > MaximumDeviationInMeters)
            {
                return routeProgress;
            }

            return new RouteProgress
            {
                Route = routeProgress.Route,
                TravelledDistanceInMeters = routePosition.DistanceInMeters,
                TravelledFraction = Math.Min(1, routePosition.DistanceInMeters / length)
            };
        }

        /// <summary>
        /// Copies the route, because the app can change its own afterwards.
        /// </summary>
        private static MarkerRoute CopyRoute(MarkerRoute markerRoute)
        {
            return new MarkerRoute
            {
                MarkerId = markerRoute.MarkerId,

                Coordinates = markerRoute.Coordinates.Select(coordinate =>
                    new Coordinate { Latitude = coordinate.Latitude, Longitude = coordinate.Longitude })
                        .ToList(),

                RemainingColor = markerRoute.RemainingColor,
                TravelledColor = markerRoute.TravelledColor,
                Width = markerRoute.Width
            };
        }
    }
}
