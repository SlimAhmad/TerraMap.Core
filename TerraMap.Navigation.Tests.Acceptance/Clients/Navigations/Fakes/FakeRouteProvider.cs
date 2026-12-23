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

namespace TerraMap.Navigation.Tests.Acceptance.Clients.Navigations
{
    // Draws straight roads between the waypoints, with a turn at each corner that it knows.
    internal class FakeRouteProvider : IRouteProvider
    {
        private const double MetersPerDegree = 111_195;
        private const double SpeedInMetersPerSecond = 10;
        private readonly Coordinate corner;

        public FakeRouteProvider(Coordinate corner) =>
            this.corner = corner;

        public string Name => "Fake";

        public RouteCapabilities Capabilities { get; } = new RouteCapabilities
        {
            Profiles = [RouteProfile.Driving],
            MaximumWaypointCount = 10
        };

        public List<RouteRequest> RouteRequests { get; } = [];

        public async ValueTask<List<Route>> GetRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            RouteRequests.Add(routeRequest);
            Coordinate start = routeRequest.Waypoints[0];
            Coordinate end = routeRequest.Waypoints[^1];
            RouteStep firstStep = CreateStep(start, this.corner, RouteManeuverType.Depart, "First Street");
            RouteStep secondStep = CreateStep(this.corner, end, RouteManeuverType.Turn, "Second Street");
            secondStep.ManeuverDirection = RouteManeuverDirection.Left;
            RouteStep lastStep = CreateStep(end, end, RouteManeuverType.Arrive, roadName: null);
            List<RouteStep> steps = [firstStep, secondStep, lastStep];
            double distance = steps.Sum(step => step.DistanceInMeters);
            TimeSpan duration = TimeSpan.FromSeconds(distance / SpeedInMetersPerSecond);

            var leg = new RouteLeg
            {
                DistanceInMeters = distance,
                Duration = duration,
                Steps = steps
            };

            var route = new Route
            {
                Path = CreateLine(start, this.corner, end),
                DistanceInMeters = distance,
                Duration = duration,
                Legs = [leg]
            };

            return [route];
        }

        private static RouteStep CreateStep(
            Coordinate start,
            Coordinate end,
            RouteManeuverType maneuverType,
            string roadName)
        {
            double distance = double.Hypot(
                end.Latitude - start.Latitude,
                end.Longitude - start.Longitude) * MetersPerDegree;

            return new RouteStep
            {
                Path = CreateLine(start, end),
                DistanceInMeters = distance,
                Duration = TimeSpan.FromSeconds(distance / SpeedInMetersPerSecond),
                RoadName = roadName,
                ManeuverCoordinate = start,
                ManeuverType = maneuverType
            };
        }

        private static LineString CreateLine(params Coordinate[] coordinates)
        {
            var line = new LineString();
            line.Coordinates = [.. coordinates];

            return line;
        }
    }
}
