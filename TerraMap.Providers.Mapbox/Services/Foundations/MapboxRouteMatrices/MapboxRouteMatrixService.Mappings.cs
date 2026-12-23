// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal partial class MapboxRouteMatrixService
    {
        private const string NoRouteCode = "NoRoute";

        private static string MapToMapboxCoordinates(IEnumerable<Coordinate> coordinates)
        {
            return string.Join(";", coordinates.Select(coordinate =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{coordinate.Longitude:0.#######},{coordinate.Latitude:0.#######}")));
        }

        private static string MapToMapboxIndexes(int start, int count) =>
            string.Join(";", Enumerable.Range(start, count));

        private static RouteMatrix MapToRouteMatrix(
            MapboxTableResponse mapboxTableResponse,
            int originCount,
            int destinationCount)
        {
            IEnumerable<RouteMatrixCell> routeMatrixCells =
                from originIndex in Enumerable.Range(start: 0, originCount)
                from destinationIndex in Enumerable.Range(start: 0, destinationCount)
                select MapToRouteMatrixCell(mapboxTableResponse, originIndex, destinationIndex);

            var routeMatrix = new RouteMatrix();
            routeMatrix.Cells = routeMatrixCells.ToList();

            return routeMatrix;
        }

        // Mapbox says that there is no way between any of the coordinates with a code instead of a table.
        private static RouteMatrixCell MapToRouteMatrixCell(
            MapboxTableResponse mapboxTableResponse,
            int originIndex,
            int destinationIndex)
        {
            bool isTable = mapboxTableResponse.Durations is not null;
            double? duration = isTable ? mapboxTableResponse.Durations[originIndex][destinationIndex] : null;
            double? distance = isTable ? mapboxTableResponse.Distances[originIndex][destinationIndex] : null;

            return new RouteMatrixCell
            {
                OriginIndex = originIndex,
                DestinationIndex = destinationIndex,
                Duration = duration is null ? null : TimeSpan.FromSeconds(duration.Value),
                DistanceInMeters = distance
            };
        }
    }
}
