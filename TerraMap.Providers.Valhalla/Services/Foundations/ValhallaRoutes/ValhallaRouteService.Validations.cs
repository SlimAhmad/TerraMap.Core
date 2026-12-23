// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullValhallaRouteRequestException(message: "Valhalla route request is null.");
            }
        }

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);
        }
    }
}
