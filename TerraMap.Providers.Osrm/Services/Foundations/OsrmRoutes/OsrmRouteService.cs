// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService : IOsrmRouteService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmRouteService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteRequestOnRetrieve(routeRequest);

            string coordinates = OsrmRouteMappings.MapToOsrmCoordinates(routeRequest.Waypoints);

            OsrmRouteResponse osrmRouteResponse =
                await this.osrmBroker.GetRouteResponseAsync(
                    routeRequest.Profile,
                    coordinates,
                    routeRequest.IsAlternativesIncluded,
                    cancellationToken);

            ValidateOsrmRouteResponse(osrmRouteResponse);

            return MapToRoutes(osrmRouteResponse);
        }, cancellationToken);
    }
}
