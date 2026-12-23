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

namespace TerraMap.Providers.Valhalla
{
    internal static class ValhallaRouteMappings
    {
        internal static ValhallaLocation MapToValhallaLocation(Coordinate waypoint) =>
            new ValhallaLocation { Lat = waypoint.Latitude, Lon = waypoint.Longitude };

        internal static string MapToCosting(RouteProfile routeProfile) => routeProfile switch
        {
            RouteProfile.Cycling => "bicycle",
            RouteProfile.Walking => "pedestrian",
            RouteProfile.Trucking => "truck",
            _ => "auto"
        };

        // Valhalla assumes a usual truck or car for each measure that isn't given.
        internal static ValhallaCostingOptions MapToCostingOptions(RouteProfile routeProfile, RouteVehicle routeVehicle)
        {
            return (routeProfile, routeVehicle) switch
            {
                (_, null) => null,

                (RouteProfile.Trucking, _) => new ValhallaCostingOptions
                {
                    Truck = new ValhallaVehicleOptions
                    {
                        Height = routeVehicle.HeightInMeters,
                        Width = routeVehicle.WidthInMeters,
                        Length = routeVehicle.LengthInMeters,
                        Weight = routeVehicle.WeightInTonnes,
                        AxleLoad = routeVehicle.AxleLoadInTonnes,
                        Hazmat = routeVehicle.IsCarryingHazardousGoods
                    }
                },

                (RouteProfile.Driving, _) => new ValhallaCostingOptions
                {
                    Auto = new ValhallaVehicleOptions
                    {
                        Height = routeVehicle.HeightInMeters,
                        Width = routeVehicle.WidthInMeters
                    }
                },

                _ => null
            };
        }

        internal static Dictionary<RouteProfile, List<RouteVehicleLimit>> CreateVehicleLimits()
        {
            return new Dictionary<RouteProfile, List<RouteVehicleLimit>>
            {
                [RouteProfile.Driving] = [RouteVehicleLimit.Height, RouteVehicleLimit.Width],

                [RouteProfile.Trucking] =
                [
                    RouteVehicleLimit.Height,
                    RouteVehicleLimit.Width,
                    RouteVehicleLimit.Length,
                    RouteVehicleLimit.Weight,
                    RouteVehicleLimit.AxleLoad,
                    RouteVehicleLimit.HazardousGoods
                ]
            };
        }

        internal static Route MapToRoute(ValhallaRoute valhallaRoute)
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
