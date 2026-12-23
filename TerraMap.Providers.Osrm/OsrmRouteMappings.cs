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
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm
{
    internal static class OsrmRouteMappings
    {
        internal static string MapToOsrmCoordinates(IEnumerable<Coordinate> coordinates)
        {
            return string.Join(";", coordinates.Select(coordinate =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{coordinate.Longitude:0.#######},{coordinate.Latitude:0.#######}")));
        }

        internal static Route MapToRoute(OsrmRoute osrmRoute)
        {
            return new Route
            {
                Path = MapToLineString(osrmRoute.Geometry),
                DistanceInMeters = osrmRoute.Distance,
                Duration = TimeSpan.FromSeconds(osrmRoute.Duration),
                Legs = osrmRoute.Legs.Select(MapToRouteLeg).ToList()
            };
        }

        private static RouteLeg MapToRouteLeg(OsrmLeg osrmLeg)
        {
            return new RouteLeg
            {
                DistanceInMeters = osrmLeg.Distance,
                Duration = TimeSpan.FromSeconds(osrmLeg.Duration),
                Steps = osrmLeg.Steps.Select(MapToRouteStep).ToList()
            };
        }

        private static RouteStep MapToRouteStep(OsrmStep osrmStep)
        {
            return new RouteStep
            {
                Path = MapToLineString(osrmStep.Geometry),
                DistanceInMeters = osrmStep.Distance,
                Duration = TimeSpan.FromSeconds(osrmStep.Duration),
                RoadName = string.IsNullOrWhiteSpace(osrmStep.Name) ? null : osrmStep.Name,
                ManeuverCoordinate = MapToCoordinate(osrmStep.Maneuver.Location),
                ManeuverType = MapToManeuverType(osrmStep.Maneuver.Type),
                ManeuverDirection = MapToManeuverDirection(osrmStep.Maneuver.Modifier),
                RoundaboutExit = osrmStep.Maneuver.Exit
            };
        }

        private static LineString MapToLineString(OsrmGeometry osrmGeometry) =>
            new LineString { Coordinates = osrmGeometry.Coordinates.Select(MapToCoordinate).ToList() };

        private static Coordinate MapToCoordinate(double[] position) =>
            new Coordinate { Latitude = position[1], Longitude = position[0] };

        // OSRM asks clients to treat a type that they don't know as a plain continuation.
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
