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
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService
    {
        private const string SuccessCode = "Ok";
        private const string NoTableCode = "NoTable";

        private static string MapToOsrmCoordinates(IEnumerable<Coordinate> coordinates)
        {
            return string.Join(";", coordinates.Select(coordinate =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{coordinate.Longitude:0.#######},{coordinate.Latitude:0.#######}")));
        }

        private static string MapToOsrmIndexes(int start, int count) =>
            string.Join(";", Enumerable.Range(start, count));

        private static RouteMatrix MapToRouteMatrix(
            OsrmTableResponse osrmTableResponse,
            int originCount,
            int destinationCount)
        {
            IEnumerable<RouteMatrixCell> routeMatrixCells =
                from originIndex in Enumerable.Range(start: 0, originCount)
                from destinationIndex in Enumerable.Range(start: 0, destinationCount)
                select MapToRouteMatrixCell(osrmTableResponse, originIndex, destinationIndex);

            var routeMatrix = new RouteMatrix();
            routeMatrix.Cells = routeMatrixCells.ToList();

            return routeMatrix;
        }

        // OSRM says that there is no way between any of the coordinates with a code instead of a table.
        private static RouteMatrixCell MapToRouteMatrixCell(
            OsrmTableResponse osrmTableResponse,
            int originIndex,
            int destinationIndex)
        {
            bool isTable = osrmTableResponse.Code is SuccessCode;
            double? duration = isTable ? osrmTableResponse.Durations[originIndex][destinationIndex] : null;
            double? distance = isTable ? osrmTableResponse.Distances[originIndex][destinationIndex] : null;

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
