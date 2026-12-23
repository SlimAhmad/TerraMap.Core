// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Markers.Geometries
{
    internal static class MarkerPath
    {
        private const double EarthRadiusInMeters = 6371008.8;
        private const double DegreesToRadians = Math.PI / 180;

        /// <summary>
        /// A marker turns in the first part of its movement, as a car turns before it drives on.
        /// </summary>
        private const double TurnSpeed = 3;

        /// <summary>
        /// Gets the length of a short way. Vehicles move a few meters at a time, so the earth counts
        /// as flat.
        /// </summary>
        internal static double GetDistanceInMeters(Coordinate startCoordinate, Coordinate endCoordinate)
        {
            (double x, double y) = GetDifference(startCoordinate, endCoordinate);

            return Math.Sqrt(x * x + y * y) * DegreesToRadians * EarthRadiusInMeters;
        }

        /// <summary>
        /// Gets the direction of a short way in degrees clockwise from north, from 0 to 360.
        /// </summary>
        internal static double GetBearing(Coordinate startCoordinate, Coordinate endCoordinate)
        {
            (double x, double y) = GetDifference(startCoordinate, endCoordinate);

            return (Math.Atan2(x, y) / DegreesToRadians + 360) % 360;
        }

        internal static Coordinate GetCoordinate(
            Coordinate startCoordinate,
            Coordinate endCoordinate,
            double fraction)
        {
            double longitudeDifference =
                Math.IEEERemainder(endCoordinate.Longitude - startCoordinate.Longitude, 360);

            return new Coordinate
            {
                Latitude = startCoordinate.Latitude
                    + (endCoordinate.Latitude - startCoordinate.Latitude) * fraction,

                Longitude = Math.IEEERemainder(
                    startCoordinate.Longitude + longitudeDifference * fraction,
                    360)
            };
        }

        /// <summary>
        /// Gets the rotation during a movement. It turns the short way round.
        /// </summary>
        internal static double GetRotation(double startRotation, double endRotation, double fraction)
        {
            double turn = Math.IEEERemainder(endRotation - startRotation, 360);

            return startRotation + turn * Math.Min(1, fraction * TurnSpeed);
        }

        /// <summary>
        /// Gets the way to the east and to the north in degrees of latitude.
        /// </summary>
        internal static (double X, double Y) GetDifference(Coordinate startCoordinate, Coordinate endCoordinate)
        {
            double latitude = (startCoordinate.Latitude + endCoordinate.Latitude) / 2 * DegreesToRadians;

            double longitudeDifference =
                Math.IEEERemainder(endCoordinate.Longitude - startCoordinate.Longitude, 360);

            return (
                X: longitudeDifference * Math.Cos(latitude),
                Y: endCoordinate.Latitude - startCoordinate.Latitude);
        }
    }
}
