// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Performance.Brokers
{
    /// <summary>
    /// Moves one meter east along the equator each time that it's asked for a location.
    /// </summary>
    internal class LocalLocationProvider : ILocationProvider
    {
        private const double DegreesPerMeter = 1 / 111_195.0;
        private readonly DateTimeOffset startedAt = DateTimeOffset.UtcNow;
        private int locationCount;

        public string Name => "Local";
        public LocationCapabilities Capabilities { get; } = new LocationCapabilities();

        public async ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            this.locationCount++;

            return new Location
            {
                Coordinate = new Coordinate { Latitude = 0, Longitude = this.locationCount * DegreesPerMeter },
                RecordedAt = this.startedAt.AddSeconds(this.locationCount),
                AccuracyInMeters = 5
            };
        }
    }
}
