// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Samples.Avalonia.Brokers.Locations
{
    /// <summary>
    /// Stands in for a GPS on a computer, which has none: it is always in Yaba, Lagos.
    /// </summary>
    public class FixedLocationBroker : ILocationBroker
    {
        public event EventHandler<Location> LocationChanged;

        public ValueTask StartListeningAsync()
        {
            LocationChanged?.Invoke(this, new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5095, Longitude = 3.3711 },
                RecordedAt = DateTimeOffset.UtcNow,
                AccuracyInMeters = 5
            });

            return ValueTask.CompletedTask;
        }
    }
}
