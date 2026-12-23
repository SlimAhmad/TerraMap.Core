// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Navigation.Models.Brokers.Geometries;

namespace TerraMap.Navigation.Brokers.Geometries
{
    internal interface IGeometryBroker
    {
        ValueTask<double> GetLengthInMetersAsync(LineString lineString);

        ValueTask<RoutePosition> GetRoutePositionAsync(
            LineString lineString,
            Coordinate coordinate,
            double minimumDistanceInMeters,
            double maximumDistanceInMeters);
    }
}
