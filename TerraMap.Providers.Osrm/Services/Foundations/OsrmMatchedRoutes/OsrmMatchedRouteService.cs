// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService : IOsrmMatchedRouteService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmMatchedRouteService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMatchedRouteRequestOnRetrieve(matchedRouteRequest);

            List<TracePoint> tracePoints = matchedRouteRequest.Points;

            OsrmMatchResponse osrmMatchResponse =
                await this.osrmBroker.GetMatchResponseAsync(
                    matchedRouteRequest.Profile,
                    coordinates: MapToOsrmCoordinates(tracePoints.Select(point => point.Coordinate)),
                    timestamps: MapToOsrmTimestamps(tracePoints),
                    radiuses: MapToOsrmRadiuses(tracePoints),
                    cancellationToken);

            ValidateOsrmMatchResponse(osrmMatchResponse);

            return MapToMatchedRoutes(osrmMatchResponse);
        }, cancellationToken);
    }
}
