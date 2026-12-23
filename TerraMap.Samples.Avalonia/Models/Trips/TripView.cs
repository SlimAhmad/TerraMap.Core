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

        /// <summary>
        /// Gets or sets the name of the start, or null if the trip starts where the device is.
        /// </summary>
        public string StartName { get; set; }

        /// <summary>
        /// Gets or sets the name of the destination, or null if there is none yet.
        /// </summary>
        public string DestinationName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user has moved the map, so that it doesn't
        /// follow the car.
        /// </summary>
        public bool IsMapMoved { get; set; }

        public bool IsRunning =>
            Stage is TripStage.FindingRoute or TripStage.Driving;

        public bool IsStartPossible =>
            Stage is TripStage.ReadyToStart;

        /// <summary>
        /// Gets a value indicating whether the trip can only be driven on the screen, because it
        /// doesn't start where the device is.
        /// </summary>
        public bool IsSimulationRequired =>
            StartName is not null;
    }
}
