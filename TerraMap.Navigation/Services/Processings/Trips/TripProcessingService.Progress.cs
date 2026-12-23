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
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
    {
        // Locations jump around a little, so a traveller may seem to go back. The search ahead is
        // short at first, so that a road that is driven twice doesn't skip a part of the trip.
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
    }
}
