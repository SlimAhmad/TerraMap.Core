// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Markers.Geometries
{
    internal static class RoutePath
    {
        internal static double GetLengthInMeters(List<Coordinate> coordinates) =>
            throw new NotImplementedException();

        internal static RoutePosition GetPosition(
            List<Coordinate> coordinates,
            Coordinate coordinate,
            double minimumDistance,
            double maximumDistance) =>
            throw new NotImplementedException();

        internal static List<Coordinate> GetRemainingCoordinates(List<Coordinate> coordinates, double fraction) =>
            throw new NotImplementedException();
    }
}
