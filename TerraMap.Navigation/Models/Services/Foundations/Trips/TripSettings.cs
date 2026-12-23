// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Navigation.Models.Services.Foundations.Trips
{
    internal class TripSettings
    {
        public double MaximumRouteDistanceInMeters { get; set; }
        public int OffRouteLocationCount { get; set; }
        public double ArrivalDistanceInMeters { get; set; }
        public List<double> InstructionDistancesInMeters { get; set; }
    }
}
