// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Blazor.Models.Routes
{
    /// <summary>
    /// Finds the position of a vehicle that has driven a distance along a route.
    /// </summary>
    internal class RoutePath
    {
        private const double MetersPerDegree = 111_320;
        private readonly List<Coordinate> coordinates;

        public RoutePath(List<Coordinate> coordinates)
        {
            this.coordinates = coordinates;

            for (int index = 1; index < coordinates.Count; index++)
            {
                Length += GetDistance(coordinates[index - 1], coordinates[index]);
            }
        }

        /// <summary>
        /// Gets the length of the route in meters.
        /// </summary>
        public double Length { get; }

        public Coordinate GetCoordinate(double distance)
        {
            double remainingDistance = distance;

            for (int index = 1; index < this.coordinates.Count; index++)
            {
                Coordinate start = this.coordinates[index - 1];
                Coordinate end = this.coordinates[index];
                double partDistance = GetDistance(start, end);

                if (remainingDistance <= partDistance)
                {
                    double fraction = remainingDistance / partDistance;

                    return new Coordinate
                    {
                        Latitude = start.Latitude + (end.Latitude - start.Latitude) * fraction,
                        Longitude = start.Longitude + (end.Longitude - start.Longitude) * fraction
                    };
                }

                remainingDistance -= partDistance;
            }

            return this.coordinates[^1];
        }

        private static double GetDistance(Coordinate start, Coordinate end)
        {
            double latitudeDistance = end.Latitude - start.Latitude;

            double longitudeDistance =
                (end.Longitude - start.Longitude) * Math.Cos(double.DegreesToRadians(start.Latitude));

            return Math.Sqrt(
                latitudeDistance * latitudeDistance + longitudeDistance * longitudeDistance) * MetersPerDegree;
        }
    }
}
