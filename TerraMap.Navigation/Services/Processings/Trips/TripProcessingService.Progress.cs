// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
    {
        // Locations jump around a little, so a traveller may seem to go back. The search ahead is
        // short at first, so that a road that is driven twice doesn't skip a part of the trip.
        private const double BacktrackDistanceInMeters = 50;
        private const double LookAheadDistanceInMeters = 1000;
        private const double StepToleranceInMeters = 1;

        private async ValueTask ResetProgressAsync(Trip trip, NavigationStatus navigationStatus)
        {
            trip.OffRouteLocationCount = 0;
            trip.AnnouncedStepIndex = 0;
            trip.AnnouncedDistanceInMeters = 0;
            trip.VoiceInstruction = null;
            trip.Status = navigationStatus;

            await MoveAlongRouteAsync(
                trip,
                routeCoordinate: trip.Route.Path.Coordinates[0],
                travelledDistanceInMeters: 0);
        }

        private async ValueTask<(List<RouteStep> Steps, int NextStepIndex)> MoveAlongRouteAsync(
            Trip trip,
            Coordinate routeCoordinate,
            double travelledDistanceInMeters)
        {
            double routeLengthInMeters =
                await this.geometryBroker.GetLengthInMetersAsync(trip.Route.Path);

            List<RouteStep> steps =
                (trip.Route.Legs ?? []).SelectMany(leg => leg.Steps ?? []).ToList();

            // The lengths that a provider reports differ a little from the length of its line.
            double stepsLengthInMeters = steps.Sum(step => step.DistanceInMeters);
            double scale = stepsLengthInMeters > 0 ? routeLengthInMeters / stepsLengthInMeters : 0;
            int nextStepIndex = 0;
            double nextStepStartInMeters = 0;

            while (nextStepIndex < steps.Count
                && nextStepStartInMeters <= travelledDistanceInMeters + StepToleranceInMeters)
            {
                nextStepStartInMeters += steps[nextStepIndex].DistanceInMeters * scale;
                nextStepIndex++;
            }

            trip.RouteCoordinate = routeCoordinate;
            trip.TravelledDistanceInMeters = travelledDistanceInMeters;
            trip.RemainingDistanceInMeters = Math.Max(0, routeLengthInMeters - travelledDistanceInMeters);
            trip.CurrentStep = steps.ElementAtOrDefault(nextStepIndex - 1);
            trip.NextStep = steps.ElementAtOrDefault(nextStepIndex);

            trip.DistanceToNextStepInMeters = trip.NextStep is null
                ? trip.RemainingDistanceInMeters
                : Math.Max(0, nextStepStartInMeters - travelledDistanceInMeters);

            trip.RemainingDuration = GetRemainingDuration(
                trip,
                steps,
                nextStepIndex,
                routeLengthInMeters,
                scale);

            return (steps, nextStepIndex);
        }

        private static TimeSpan GetRemainingDuration(
            Trip trip,
            List<RouteStep> steps,
            int nextStepIndex,
            double routeLengthInMeters,
            double scale)
        {
            if (trip.CurrentStep is null)
            {
                return routeLengthInMeters > 0
                    ? trip.Route.Duration * (trip.RemainingDistanceInMeters / routeLengthInMeters)
                    : TimeSpan.Zero;
            }

            double currentLengthInMeters = trip.CurrentStep.DistanceInMeters * scale;

            double currentFraction = currentLengthInMeters > 0
                ? Math.Min(1, trip.DistanceToNextStepInMeters / currentLengthInMeters)
                : 0;

            return steps.Skip(nextStepIndex)
                .Aggregate(
                    seed: trip.CurrentStep.Duration * currentFraction,
                    (duration, step) => duration + step.Duration);
        }

        private async ValueTask<RoutePosition> GetRoutePositionAsync(
            Trip trip,
            Coordinate coordinate,
            double allowedDistanceInMeters)
        {
            double minimumDistanceInMeters =
                Math.Max(0, trip.TravelledDistanceInMeters - BacktrackDistanceInMeters);

            RoutePosition routePosition = await this.geometryBroker.GetRoutePositionAsync(
                trip.Route.Path,
                coordinate,
                minimumDistanceInMeters,
                maximumDistanceInMeters: trip.TravelledDistanceInMeters + LookAheadDistanceInMeters);

            return routePosition?.DistanceFromRouteInMeters <= allowedDistanceInMeters
                ? routePosition
                : await this.geometryBroker.GetRoutePositionAsync(
                    trip.Route.Path,
                    coordinate,
                    minimumDistanceInMeters,
                    maximumDistanceInMeters: double.MaxValue);
        }

        private static void MarkOffRoute(Trip trip)
        {
            trip.OffRouteLocationCount++;
            trip.RouteCoordinate = null;

            if (trip.OffRouteLocationCount >= trip.Settings.OffRouteLocationCount)
            {
                trip.Status = NavigationStatus.OffRoute;
            }
        }

        // Each instruction is spoken once for each distance. When the traveller is already closer
        // than several of them, only the closest one is spoken.
        private static void AnnounceNextStep(Trip trip, int nextStepIndex)
        {
            double announcedDistanceInMeters =
                trip.Settings.InstructionDistancesInMeters
                    .Where(distance => distance >= trip.DistanceToNextStepInMeters)
                        .DefaultIfEmpty(0)
                            .Min();

            // A location that jumps back over a turn makes the turn the next step again.
            bool isAnnounced = trip.AnnouncedStepIndex > nextStepIndex
                || (trip.AnnouncedStepIndex == nextStepIndex
                    && trip.AnnouncedDistanceInMeters <= announcedDistanceInMeters);

            if (trip.NextStep is null || announcedDistanceInMeters is 0 || isAnnounced)
            {
                return;
            }

            bool isClose =
                announcedDistanceInMeters <= trip.Settings.InstructionDistancesInMeters.Min();

            trip.AnnouncedStepIndex = nextStepIndex;
            trip.AnnouncedDistanceInMeters = announcedDistanceInMeters;

            double spokenDistanceInMeters = isClose ? 0 : trip.DistanceToNextStepInMeters;

            trip.VoiceInstruction = new VoiceInstruction
            {
                Text = trip.NextStep.Instruction is null
                    ? DescribeStep(trip.NextStep, spokenDistanceInMeters)
                    : AddDistance(trip.NextStep.Instruction, trip.Request.Language, spokenDistanceInMeters),

                Language = trip.NextStep.Instruction is null ? "en" : trip.Request.Language
            };
        }
    }
}
