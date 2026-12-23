// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxTripProgress
    {
        public MapboxTripState State { get; set; }
        public bool IsRerouted { get; set; }
        public MapboxRoute Route { get; set; }
        public int LegIndex { get; set; }
        public int StepIndex { get; set; }
        public double StepDistanceRemaining { get; set; }
        public double DistanceRemaining { get; set; }
        public double DurationRemaining { get; set; }
        public MapboxLocation RawLocation { get; set; }
        public MapboxLocation EnhancedLocation { get; set; }
        public string VoiceAnnouncement { get; set; }
        public string VoiceLanguage { get; set; }
    }
}
