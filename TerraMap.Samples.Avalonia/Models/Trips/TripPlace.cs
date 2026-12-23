// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Avalonia.Models.Trips
{
    /// <summary>
    /// A place to start from or to go to.
    /// </summary>
    public class TripPlace
    {
        public string Name { get; set; }
        public string Detail { get; set; }
        public Coordinate Coordinate { get; set; }
    }
}
