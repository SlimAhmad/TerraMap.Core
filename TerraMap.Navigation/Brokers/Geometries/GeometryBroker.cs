// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Navigation.Geometries;
using TerraMap.Navigation.Models.Brokers.Geometries;

namespace TerraMap.Navigation.Brokers.Geometries
{
    internal class GeometryBroker : IGeometryBroker
    {
        public async ValueTask<double> GetLengthInMetersAsync(LineString lineString) =>
            RouteLine.GetLengthInMeters(lineString.Coordinates);

        public async ValueTask<RoutePosition> GetRoutePositionAsync(
            LineString lineString,
            Coordinate coordinate,
            double minimumDistanceInMeters,
            double maximumDistanceInMeters)
        {
            return RouteLine.GetPosition(
                lineString.Coordinates,
                coordinate,
                minimumDistanceInMeters,
                maximumDistanceInMeters);
        }
    }
}
