// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        // Mapbox has no alternatives on foot.
        private static bool IsAlternativesPossible(RouteRequest routeRequest) =>
            routeRequest.IsAlternativesIncluded && routeRequest.Profile is not RouteProfile.Walking;

        private static string MapToMapboxCoordinates(List<Coordinate> waypoints)
        {
            return string.Join(";", waypoints.Select(waypoint =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{waypoint.Longitude:0.#######},{waypoint.Latitude:0.#######}")));
        }

        // Mapbox says that there is no way through the waypoints with a code instead of a route.
        private static List<Route> MapToRoutes(MapboxRouteResponse mapboxRouteResponse)
        {
            return mapboxRouteResponse.Code is SuccessCode
                ? mapboxRouteResponse.Routes.Select(MapToRoute).ToList()
                : [];
        }

        private static Route MapToRoute(MapboxRoute mapboxRoute)
        {
            return new Route
            {
                Path = MapToLineString(mapboxRoute.Geometry),
                DistanceInMeters = mapboxRoute.Distance,
                Duration = TimeSpan.FromSeconds(mapboxRoute.Duration),
                Legs = mapboxRoute.Legs.Select(MapToRouteLeg).ToList()
            };
        }

        private static RouteLeg MapToRouteLeg(MapboxLeg mapboxLeg)
        {
            return new RouteLeg
            {
                DistanceInMeters = mapboxLeg.Distance,
                Duration = TimeSpan.FromSeconds(mapboxLeg.Duration),
                Steps = mapboxLeg.Steps.Select(MapToRouteStep).ToList()
            };
        }

        private static RouteStep MapToRouteStep(MapboxStep mapboxStep)
        {
            return new RouteStep
            {
                Path = MapToLineString(mapboxStep.Geometry),
                DistanceInMeters = mapboxStep.Distance,
                Duration = TimeSpan.FromSeconds(mapboxStep.Duration),
                RoadName = string.IsNullOrWhiteSpace(mapboxStep.Name) ? null : mapboxStep.Name,
                ManeuverCoordinate = MapToCoordinate(mapboxStep.Maneuver.Location),
                ManeuverType = MapToManeuverType(mapboxStep.Maneuver.Type),
                ManeuverDirection = MapToManeuverDirection(mapboxStep.Maneuver.Modifier),
                RoundaboutExit = mapboxStep.Maneuver.Exit,
                Instruction = mapboxStep.Maneuver.Instruction
            };
        }

        private static LineString MapToLineString(MapboxGeometry mapboxGeometry) =>
            new LineString { Coordinates = mapboxGeometry.Coordinates.Select(MapToCoordinate).ToList() };

        private static Coordinate MapToCoordinate(double[] position) =>
            new Coordinate { Latitude = position[1], Longitude = position[0] };

        // A type that isn't known here is a plain continuation.
        private static RouteManeuverType MapToManeuverType(string type) => type switch
        {
            "depart" => RouteManeuverType.Depart,
            "arrive" => RouteManeuverType.Arrive,
            "turn" or "end of road" or "roundabout turn" => RouteManeuverType.Turn,
            "merge" => RouteManeuverType.Merge,
            "fork" => RouteManeuverType.Fork,
            "on ramp" => RouteManeuverType.EnterRamp,
            "off ramp" => RouteManeuverType.ExitRamp,
            "roundabout" or "rotary" => RouteManeuverType.Roundabout,
            "exit roundabout" or "exit rotary" => RouteManeuverType.ExitRoundabout,
            _ => RouteManeuverType.Continue
        };

        private static RouteManeuverDirection MapToManeuverDirection(string modifier) => modifier switch
        {
            "straight" => RouteManeuverDirection.Straight,
            "slight right" => RouteManeuverDirection.SlightRight,
            "right" => RouteManeuverDirection.Right,
            "sharp right" => RouteManeuverDirection.SharpRight,
            "uturn" => RouteManeuverDirection.UTurn,
            "sharp left" => RouteManeuverDirection.SharpLeft,
            "left" => RouteManeuverDirection.Left,
            "slight left" => RouteManeuverDirection.SlightLeft,
            _ => RouteManeuverDirection.None
        };
    }
}
