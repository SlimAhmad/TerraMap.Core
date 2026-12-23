// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private static string DescribeProgress(NavigationProgress progress)
        {
            return progress.Status switch
            {
                NavigationStatus.Arrived => "You have arrived",
                NavigationStatus.OffRoute => "Finding a new route",
                _ when progress.NextStep is null => "Follow the route",
                _ => $"{DescribeDistance(progress.DistanceToNextStepInMeters)}: {DescribeStep(progress.NextStep)}"
            };
        }

        private static string DescribeRemainder(NavigationProgress progress)
        {
            if (progress.Status is NavigationStatus.Arrived)
            {
                return "Choose another place to go again.";
            }

            DateTime arrivalTime = DateTime.Now + progress.RemainingDuration;

            return string.Create(
                CultureInfo.CurrentCulture,
                $"{DescribeDistance(progress.RemainingDistanceInMeters)} left, {DescribeDuration(progress.RemainingDuration)}, arrival {arrivalTime:t}");
        }

        private static string DescribeDuration(TimeSpan duration)
        {
            double minutes = Math.Ceiling(duration.TotalMinutes);

            return minutes < 60
                ? string.Create(CultureInfo.CurrentCulture, $"{minutes:0} min")
                : string.Create(CultureInfo.CurrentCulture, $"{Math.Floor(minutes / 60):0} h {minutes % 60:0} min");
        }

        private static string DescribeDistance(double distanceInMeters)
        {
            return distanceInMeters < 1000
                ? string.Create(CultureInfo.CurrentCulture, $"{Math.Round(distanceInMeters / 10) * 10:0} m")
                : string.Create(CultureInfo.CurrentCulture, $"{distanceInMeters / 1000:0.0} km");
        }

        // OSRM gives no instructions in words.
        private static string DescribeStep(RouteStep step)
        {
            string maneuver = step.Instruction ?? DescribeManeuver(step);

            return step.Instruction is not null
                || step.ManeuverType is RouteManeuverType.Arrive
                || string.IsNullOrWhiteSpace(step.RoadName)
                    ? maneuver
                    : $"{maneuver} onto {step.RoadName}";
        }

        private static string DescribeManeuver(RouteStep step)
        {
            string direction = DescribeDirection(step.ManeuverDirection);

            return step.ManeuverType switch
            {
                RouteManeuverType.Arrive => "arrive",
                RouteManeuverType.Merge => "merge",
                RouteManeuverType.EnterRamp => "take the ramp",
                RouteManeuverType.ExitRamp => "take the exit",
                RouteManeuverType.ExitRoundabout => "leave the roundabout",
                RouteManeuverType.Roundabout when step.RoundaboutExit is null => "enter the roundabout",
                RouteManeuverType.Roundabout => $"take exit {step.RoundaboutExit} at the roundabout",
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
