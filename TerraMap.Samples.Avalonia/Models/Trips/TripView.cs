// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Samples.Avalonia.Models.Trips
{
    /// <summary>
    /// What the trip page says about the trip.
    /// </summary>
    public class TripView
    {
        public TripStage Stage { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }

        public bool IsRunning =>
            Stage is TripStage.FindingRoute or TripStage.Driving;

        public bool IsStartPossible =>
            Stage is TripStage.ReadyToStart;
    }
}
