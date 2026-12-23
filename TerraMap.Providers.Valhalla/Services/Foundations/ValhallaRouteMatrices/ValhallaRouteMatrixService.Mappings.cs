// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices
{
    internal partial class ValhallaRouteMatrixService
    {
        private const string Units = "kilometers";
        private const double MetersPerKilometer = 1000;
        private const int NoPathErrorCode = 442;

        private static ValhallaMatrixRequest MapToValhallaMatrixRequest(RouteMatrixRequest routeMatrixRequest)
        {
            return new ValhallaMatrixRequest
            {
                Sources = routeMatrixRequest.Origins.Select(ValhallaRouteMappings.MapToValhallaLocation).ToList(),

                Targets = routeMatrixRequest.Destinations
                    .Select(ValhallaRouteMappings.MapToValhallaLocation)
                        .ToList(),

                Costing = ValhallaRouteMappings.MapToCosting(routeMatrixRequest.Profile),

                CostingOptions = ValhallaRouteMappings.MapToCostingOptions(
                    routeMatrixRequest.Profile,
                    routeMatrixRequest.Vehicle),

                Units = Units
            };
        }

        // Valhalla says that there is no way between any of the coordinates with an error instead of a table.
        private static RouteMatrix MapToRouteMatrix(
            ValhallaMatrixResponse valhallaMatrixResponse,
            RouteMatrixRequest routeMatrixRequest)
        {
            List<List<ValhallaMatrixCell>> valhallaMatrixCells = valhallaMatrixResponse.SourcesToTargets;

            IEnumerable<RouteMatrixCell> routeMatrixCells =
                from originIndex in Enumerable.Range(start: 0, routeMatrixRequest.Origins.Count)
                from destinationIndex in Enumerable.Range(start: 0, routeMatrixRequest.Destinations.Count)
                select MapToRouteMatrixCell(
                    valhallaMatrixCells?[originIndex][destinationIndex],
                    originIndex,
                    destinationIndex);

            return new RouteMatrix { Cells = routeMatrixCells.ToList() };
        }

        private static RouteMatrixCell MapToRouteMatrixCell(
            ValhallaMatrixCell valhallaMatrixCell,
            int originIndex,
            int destinationIndex)
        {
            double? seconds = valhallaMatrixCell?.Time;

            return new RouteMatrixCell
            {
                OriginIndex = originIndex,
                DestinationIndex = destinationIndex,
                Duration = seconds is null ? null : TimeSpan.FromSeconds(seconds.Value),
                DistanceInMeters = seconds is null ? null : valhallaMatrixCell.Distance * MetersPerKilometer
            };
        }
    }
}
