// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService
    {
        private static MapboxTrip MapToMapboxTrip(NavigationRequest navigationRequest)
        {
            return new MapboxTrip
            {
                Request = navigationRequest,
                Coordinates = MapboxRouteMappings.MapToMapboxCoordinates(navigationRequest.Waypoints)
            };
        }

        private static NavigationSession MapToNavigationSession(MapboxTrip mapboxTrip)
        {
            return new NavigationSession
            {
                Id = mapboxTrip.Id,
                Request = mapboxTrip.Request,
                Route = MapboxRouteMappings.MapToRoute(mapboxTrip.RouteResponse.Routes[0]),
                StartedDate = mapboxTrip.StartedDate
            };
        }

        private static MapboxTripUpdate MapToMapboxTripUpdate(
            Guid tripId,
            MapboxTripProgress mapboxTripProgress)
        {
            return new MapboxTripUpdate
            {
                Progress = MapToNavigationProgress(tripId, mapboxTripProgress),
                VoiceInstruction = MapToVoiceInstruction(mapboxTripProgress)
            };
        }

        private static NavigationProgress MapToNavigationProgress(
            Guid tripId,
            MapboxTripProgress mapboxTripProgress)
        {
            Route route = MapboxRouteMappings.MapToRoute(mapboxTripProgress.Route);

            return new NavigationProgress
            {
                NavigationSessionId = tripId,
                Status = MapToNavigationStatus(mapboxTripProgress),
                Route = route,
                Location = MapToLocation(mapboxTripProgress.RawLocation),

                RouteCoordinate = mapboxTripProgress.State is MapboxTripState.OffRoute
                    ? null
                    : MapToCoordinate(mapboxTripProgress.EnhancedLocation),

                CurrentStep = route.Legs[mapboxTripProgress.LegIndex].Steps[mapboxTripProgress.StepIndex],
                NextStep = FindNextStep(route, mapboxTripProgress),
                DistanceToNextStepInMeters = mapboxTripProgress.StepDistanceRemaining,
                RemainingDistanceInMeters = mapboxTripProgress.DistanceRemaining,
                RemainingDuration = TimeSpan.FromSeconds(mapboxTripProgress.DurationRemaining)
            };
        }

        // Mapbox completes each leg of a trip, and only the last one ends at the destination.
        private static NavigationStatus MapToNavigationStatus(MapboxTripProgress mapboxTripProgress)
        {
            bool isLastLeg = mapboxTripProgress.LegIndex == mapboxTripProgress.Route.Legs.Count - 1;

            return mapboxTripProgress switch
            {
                { State: MapboxTripState.Complete } when isLastLeg => NavigationStatus.Arrived,
                { State: MapboxTripState.OffRoute } => NavigationStatus.OffRoute,
                { IsRerouted: true } => NavigationStatus.Rerouted,
                _ => NavigationStatus.OnRoute
            };
        }

        private static RouteStep FindNextStep(Route route, MapboxTripProgress mapboxTripProgress)
        {
            return route.Legs[mapboxTripProgress.LegIndex].Steps
                .Skip(mapboxTripProgress.StepIndex + 1)
                    .Concat(route.Legs.Skip(mapboxTripProgress.LegIndex + 1).SelectMany(leg => leg.Steps))
                        .FirstOrDefault();
        }

        private static Location MapToLocation(MapboxLocation mapboxLocation)
        {
            return new Location
            {
                Coordinate = MapToCoordinate(mapboxLocation),
                RecordedAt = mapboxLocation.Time,
                AccuracyInMeters = mapboxLocation.Accuracy,
                HeadingInDegrees = mapboxLocation.Bearing,
                SpeedInMetersPerSecond = mapboxLocation.Speed,
                AltitudeInMeters = mapboxLocation.Altitude
            };
        }

        private static Coordinate MapToCoordinate(MapboxLocation mapboxLocation) =>
            new Coordinate { Latitude = mapboxLocation.Latitude, Longitude = mapboxLocation.Longitude };

        private static VoiceInstruction MapToVoiceInstruction(MapboxTripProgress mapboxTripProgress)
        {
            return mapboxTripProgress.VoiceAnnouncement is null
                ? null
                : new VoiceInstruction
                {
                    Text = mapboxTripProgress.VoiceAnnouncement,
                    Language = mapboxTripProgress.VoiceLanguage
                };
        }
    }
}
