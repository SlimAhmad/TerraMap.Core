// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Navigation.Models.Brokers.Geometries;

namespace TerraMap.Navigation.Geometries
{
    internal static class RouteLine
    {
        private const double EarthRadiusInMeters = 6371008.8;
        private const double DegreesToRadians = Math.PI / 180;

        internal static double GetLengthInMeters(IReadOnlyList<Coordinate> coordinates)
        {
            throw new NotImplementedException();
        }

        // Looks only at the part of the route between the two distances, so that a route that
        // crosses or repeats itself doesn't make the traveller jump ahead.
        internal static RoutePosition GetPosition(
            IReadOnlyList<Coordinate> coordinates,
            Coordinate coordinate,
            double minimumDistanceInMeters,
            double maximumDistanceInMeters)
        {
            throw new NotImplementedException();
        }
    }
}
