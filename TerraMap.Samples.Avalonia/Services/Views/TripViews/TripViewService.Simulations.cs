// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private const double SimulatedMetersPerSecond = 20;
        private const double MetersPerDegree = 111_320;
        private static readonly TimeSpan locationInterval = TimeSpan.FromSeconds(1);

        // Locations don't arrive exactly every second. The car and the camera take a little longer
        // than that, so that neither of them stops before the next location is there.
        private static readonly TimeSpan movementDuration = locationInterval * 1.2;

        private async Task SimulateDriveAsync(List<Coordinate> path, CancellationToken cancellationToken)
        {
            using var locationTimer = new PeriodicTimer(locationInterval);
            double drivenDistance = 0;

            try
            {
                while (await locationTimer.WaitForNextTickAsync(cancellationToken))
                {
                    drivenDistance += SimulatedMetersPerSecond * locationInterval.TotalSeconds;

                    await UseLocationAsync(
                        CreateSimulatedLocation(GetCoordinate(path, drivenDistance)));
                }
            }
            catch (OperationCanceledException)
            { }
        }

        private Location CreateSimulatedLocation(Coordinate coordinate)
        {
            return new Location
            {
                Coordinate = coordinate,
                RecordedAt = GetNextRecordedAt(),
                AccuracyInMeters = 5
            };
        }

        // The clock of the GPS can be ahead of the clock of the device.
        private DateTimeOffset GetNextRecordedAt()
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            DateTimeOffset? afterLastLocation = this.location?.RecordedAt.AddMilliseconds(1);

            return afterLastLocation > now ? afterLastLocation.Value : now;
        }

        private static Coordinate GetCoordinate(List<Coordinate> path, double distanceInMeters)
        {
            double remainingDistance = distanceInMeters;

            for (int index = 1; index < path.Count; index++)
            {
                Coordinate start = path[index - 1];
                Coordinate end = path[index];
                (double east, double north) = GetOffset(start, end);
                double length = Math.Sqrt((east * east) + (north * north));

                if (remainingDistance < length)
                {
                    double fraction = remainingDistance / length;

                    return new Coordinate
                    {
                        Latitude = start.Latitude + ((end.Latitude - start.Latitude) * fraction),
                        Longitude = start.Longitude + ((end.Longitude - start.Longitude) * fraction)
                    };
                }

                remainingDistance -= length;
            }

            return path[^1];
        }

        private static (double East, double North) GetOffset(Coordinate start, Coordinate end)
        {
            double metersPerLongitude = MetersPerDegree * Math.Cos(start.Latitude * Math.PI / 180);

            return (
                East: (end.Longitude - start.Longitude) * metersPerLongitude,
                North: (end.Latitude - start.Latitude) * MetersPerDegree);
        }
    }
}
