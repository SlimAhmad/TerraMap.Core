// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
    {
        // Some route providers, such as OSRM, give no instructions in words.
        private static string DescribeStep(RouteStep step, double distanceInMeters)
        {
            string maneuver = DescribeManeuver(step);

            if (step.ManeuverType is not RouteManeuverType.Arrive
                && string.IsNullOrWhiteSpace(step.RoadName) is false)
            {
                maneuver += $" onto {step.RoadName}";
            }

            return distanceInMeters > 0
                ? $"In {DescribeDistance(distanceInMeters)}, {maneuver}."
                : $"{char.ToUpperInvariant(maneuver[0])}{maneuver[1..]}.";
        }

        // The provider's text has no distance. It can only be added to English text.
        private static string AddDistance(string instruction, string language, double distanceInMeters)
        {
            bool isEnglish = language is null
                || language.StartsWith("en", StringComparison.OrdinalIgnoreCase);

            if (distanceInMeters <= 0 || isEnglish is false)
            {
                return instruction;
            }

            bool isSentence = instruction.Length > 1 && char.IsLower(instruction[1]);

            string text = isSentence
                ? $"{char.ToLowerInvariant(instruction[0])}{instruction[1..]}"
                : instruction;

            return $"In {DescribeDistance(distanceInMeters)}, {text}";
        }

        private static string DescribeDistance(double distanceInMeters)
        {
            double roundedDistanceInMeters = Math.Max(10, Math.Round(distanceInMeters / 10) * 10);

            return roundedDistanceInMeters < 1000
                ? string.Create(CultureInfo.InvariantCulture, $"{roundedDistanceInMeters:0} meters")
                : string.Create(CultureInfo.InvariantCulture, $"{roundedDistanceInMeters / 1000:0.#} kilometers");
        }

        private static string DescribeManeuver(RouteStep step)
        {
            string direction = DescribeDirection(step.ManeuverDirection);

            return step.ManeuverType switch
            {
                RouteManeuverType.Arrive => "you will arrive",
                RouteManeuverType.Depart => "start",
                RouteManeuverType.Merge => "merge",
                RouteManeuverType.EnterRamp => "take the ramp",
                RouteManeuverType.ExitRamp => "take the exit",
                RouteManeuverType.ExitRoundabout => "leave the roundabout",

                RouteManeuverType.Roundabout => step.RoundaboutExit is null
                    ? "enter the roundabout"
                    : $"at the roundabout, take exit {step.RoundaboutExit}",

                _ when step.ManeuverDirection is RouteManeuverDirection.UTurn => "make a U-turn",
                RouteManeuverType.Fork => $"keep {direction}",
                RouteManeuverType.Turn when direction is not "straight" => $"turn {direction}",
                _ => $"continue {direction}"
            };
        }

        private static string DescribeDirection(RouteManeuverDirection direction)
        {
            return direction switch
            {
                RouteManeuverDirection.SlightRight => "slightly right",
                RouteManeuverDirection.Right => "right",
                RouteManeuverDirection.SharpRight => "sharp right",
                RouteManeuverDirection.SharpLeft => "sharp left",
                RouteManeuverDirection.Left => "left",
                RouteManeuverDirection.SlightLeft => "slightly left",
                _ => "straight"
            };
        }
    }
}
