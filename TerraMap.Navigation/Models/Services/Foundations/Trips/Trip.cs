// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Navigation.Models.Services.Foundations.Trips
{
    internal class Trip
    {
        public Guid Id { get; set; }
        public NavigationRequest Request { get; set; }
        public Route Route { get; set; }
        public TripSettings Settings { get; set; }
        public DateTimeOffset StartedDate { get; set; }
        public NavigationStatus Status { get; set; }
        public Location Location { get; set; }
        public Coordinate RouteCoordinate { get; set; }
        public RouteStep CurrentStep { get; set; }
        public RouteStep NextStep { get; set; }
        public double TravelledDistanceInMeters { get; set; }
        public double DistanceToNextStepInMeters { get; set; }
        public double RemainingDistanceInMeters { get; set; }
        public TimeSpan RemainingDuration { get; set; }
        public int OffRouteLocationCount { get; set; }
        public VoiceInstruction VoiceInstruction { get; set; }
        public int AnnouncedStepIndex { get; set; }
        public double AnnouncedDistanceInMeters { get; set; }
    }
}
