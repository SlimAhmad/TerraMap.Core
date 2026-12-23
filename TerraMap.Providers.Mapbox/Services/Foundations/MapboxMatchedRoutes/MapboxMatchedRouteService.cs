// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes
{
    internal partial class MapboxMatchedRouteService : IMapboxMatchedRouteService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxMatchedRouteService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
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

            MapboxMatchResponse mapboxMatchResponse =
                await this.mapboxBroker.GetMatchResponseAsync(
                    matchedRouteRequest.Profile,
                    coordinates: MapToMapboxCoordinates(tracePoints.Select(point => point.Coordinate)),
                    timestamps: MapToMapboxTimestamps(tracePoints),
                    radiuses: MapToMapboxRadiuses(tracePoints),
                    cancellationToken);

            ValidateMapboxMatchResponse(mapboxMatchResponse);

            return MapToMatchedRoutes(mapboxMatchResponse);
        }, cancellationToken);
    }
}
