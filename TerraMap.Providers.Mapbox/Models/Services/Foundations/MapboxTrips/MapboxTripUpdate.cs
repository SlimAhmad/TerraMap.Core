// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips
{
    internal class MapboxTripUpdate
    {
        public NavigationProgress Progress { get; set; }
        public VoiceInstruction VoiceInstruction { get; set; }
    }
}
