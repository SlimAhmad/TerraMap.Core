// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

// Adapted from GMap.NET (PureProjection.cs).
// Copyright (c) MainSoft Technology 2026. MIT License, see THIRD-PARTY-NOTICES.

using System;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Core.Geometries
{
    internal static class GreatCircle
    {
        private const double EarthRadiusInMeters = 6378137;

        internal static double GetDistanceInMeters(Coordinate startCoordinate, Coordinate endCoordinate)
        {
            double startLatitude = double.DegreesToRadians(startCoordinate.Latitude);
            double endLatitude = double.DegreesToRadians(endCoordinate.Latitude);

            double longitudeDifference =
                double.DegreesToRadians(endCoordinate.Longitude - startCoordinate.Longitude);

            double latitudeSine = Math.Sin((endLatitude - startLatitude) / 2);
            double longitudeSine = Math.Sin(longitudeDifference / 2);

            double haversine = latitudeSine * latitudeSine
                + Math.Cos(startLatitude) * Math.Cos(endLatitude) * longitudeSine * longitudeSine;

            double clampedHaversine = Math.Clamp(haversine, min: 0, max: 1);

            return 2 * EarthRadiusInMeters
                * Math.Atan2(Math.Sqrt(clampedHaversine), Math.Sqrt(1 - clampedHaversine));
        }

        internal static double GetBearingInDegrees(Coordinate startCoordinate, Coordinate endCoordinate)
        {
            double startLatitude = double.DegreesToRadians(startCoordinate.Latitude);
            double endLatitude = double.DegreesToRadians(endCoordinate.Latitude);

            double longitudeDifference =
                double.DegreesToRadians(endCoordinate.Longitude - startCoordinate.Longitude);

            double y = Math.Sin(longitudeDifference) * Math.Cos(endLatitude);

            double x = Math.Cos(startLatitude) * Math.Sin(endLatitude)
                - Math.Sin(startLatitude) * Math.Cos(endLatitude) * Math.Cos(longitudeDifference);

            return (double.RadiansToDegrees(Math.Atan2(y, x)) + 360) % 360;
        }
    }
}
