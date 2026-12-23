// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService
    {
        private static void ValidateRouteMatrixRequestIsNotNull(RouteMatrixRequest routeMatrixRequest)
        {
            if (routeMatrixRequest is null)
            {
                throw new NullOsrmRouteMatrixRequestException(message: "OSRM route matrix request is null.");
            }
        }

        private static void ValidateRouteMatrixRequestOnRetrieve(RouteMatrixRequest routeMatrixRequest)
        {
            ValidateRouteMatrixRequestIsNotNull(routeMatrixRequest);
        }
    }
}
