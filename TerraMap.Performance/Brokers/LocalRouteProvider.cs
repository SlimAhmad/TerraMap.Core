// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Performance.Brokers
{
    /// <summary>
    /// Makes one straight road along the equator with a chosen number of points.
    /// </summary>
    internal class LocalRouteProvider : IRouteProvider
    {
        private const double MetersPerDegree = 111_195;
        private const double SpeedInMetersPerSecond = 20;
        private readonly int routePoints;

        public LocalRouteProvider(int routePoints) =>
            this.routePoints = routePoints;

        public string Name => "Local";

        public RouteCapabilities Capabilities { get; } = new RouteCapabilities
        {
            Profiles = [RouteProfile.Driving],
            MaximumWaypointCount = 2
        };

        public async ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            Coordinate start = routeRequest.Waypoints[0];
            Coordinate end = routeRequest.Waypoints[^1];
            double distance = (end.Longitude - start.Longitude) * MetersPerDegree;
            TimeSpan duration = TimeSpan.FromSeconds(distance / SpeedInMetersPerSecond);
            var path = new LineString();

            path.Coordinates = Enumerable.Range(0, this.routePoints)
                .Select(point => new Coordinate
                {
                    Latitude = 0,

                    Longitude = start.Longitude
                        + (end.Longitude - start.Longitude) * point / (this.routePoints - 1)
                })
                    .ToList();

            var arrivalPath = new LineString();
            arrivalPath.Coordinates = [end, end];

            var departStep = new RouteStep
            {
                Path = path,
                DistanceInMeters = distance,
                Duration = duration,
                RoadName = "Equator Road",
                ManeuverCoordinate = start,
                ManeuverType = RouteManeuverType.Depart
            };

            var arriveStep = new RouteStep
            {
                Path = arrivalPath,
                ManeuverCoordinate = end,
                ManeuverType = RouteManeuverType.Arrive
            };

            var leg = new RouteLeg
            {
                DistanceInMeters = distance,
                Duration = duration,
                Steps = [departStep, arriveStep]
            };

            var route = new Route
            {
                Path = path,
                DistanceInMeters = distance,
                Duration = duration,
                Legs = [leg]
            };

            return [route];
        }
    }
}
