// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private const string SuccessCode = "Ok";
        private const string ResponseFormat = "osrm";
        private const string ResponseShapeFormat = "geojson";
        private const int MaximumAlternativeCount = 2;
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        private static ValhallaRouteRequest MapToValhallaRouteRequest(RouteRequest routeRequest)
        {
            return new ValhallaRouteRequest
            {
                Locations = routeRequest.Waypoints.Select(MapToValhallaLocation).ToList(),
                Costing = MapToCosting(routeRequest.Profile),
                Alternates = MapToAlternateCount(routeRequest),
                Language = routeRequest.Language,
                Format = ResponseFormat,
                ShapeFormat = ResponseShapeFormat
            };
        }

        private static ValhallaLocation MapToValhallaLocation(Coordinate waypoint) =>
            new ValhallaLocation { Lat = waypoint.Latitude, Lon = waypoint.Longitude };

        private static string MapToCosting(RouteProfile routeProfile) => routeProfile switch
        {
            RouteProfile.Cycling => "bicycle",
            RouteProfile.Walking => "pedestrian",
            RouteProfile.Trucking => "truck",
            _ => "auto"
        };

        // Valhalla has alternatives only between two points.
        private static int MapToAlternateCount(RouteRequest routeRequest)
        {
            return routeRequest.IsAlternativesIncluded && routeRequest.Waypoints.Count is 2
                ? MaximumAlternativeCount
                : 0;
        }

        // Valhalla says that there is no way through the waypoints with a code instead of a route.
        private static List<Route> MapToRoutes(ValhallaRouteResponse valhallaRouteResponse)
        {
            return valhallaRouteResponse.Code is SuccessCode
                ? valhallaRouteResponse.Routes.Select(MapToRoute).ToList()
                : [];
        }

        private static Route MapToRoute(ValhallaRoute valhallaRoute)
        {
            return new Route
            {
                Path = MapToLineString(valhallaRoute.Geometry),
                DistanceInMeters = valhallaRoute.Distance,
                Duration = TimeSpan.FromSeconds(valhallaRoute.Duration),
                Legs = valhallaRoute.Legs.Select(MapToRouteLeg).ToList()
            };
        }

        private static RouteLeg MapToRouteLeg(ValhallaLeg valhallaLeg)
        {
            return new RouteLeg
            {
                DistanceInMeters = valhallaLeg.Distance,
                Duration = TimeSpan.FromSeconds(valhallaLeg.Duration),
                Steps = valhallaLeg.Steps.Select(MapToRouteStep).ToList()
            };
        }

        private static RouteStep MapToRouteStep(ValhallaStep valhallaStep)
        {
            return new RouteStep
            {
                Path = MapToLineString(valhallaStep.Geometry),
                DistanceInMeters = valhallaStep.Distance,
                Duration = TimeSpan.FromSeconds(valhallaStep.Duration),
                RoadName = string.IsNullOrWhiteSpace(valhallaStep.Name) ? null : valhallaStep.Name,
                ManeuverCoordinate = MapToCoordinate(valhallaStep.Maneuver.Location),
                ManeuverType = MapToManeuverType(valhallaStep.Maneuver.Type),
                ManeuverDirection = MapToManeuverDirection(valhallaStep.Maneuver.Modifier),
                RoundaboutExit = valhallaStep.Maneuver.Exit,
                Instruction = valhallaStep.Maneuver.Instruction
            };
        }

        private static LineString MapToLineString(ValhallaGeometry valhallaGeometry) =>
            new LineString { Coordinates = valhallaGeometry.Coordinates.Select(MapToCoordinate).ToList() };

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
