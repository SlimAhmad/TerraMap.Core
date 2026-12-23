// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService : IMapboxOptimizedRouteService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxOptimizedRouteService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOptimizedRouteRequestOnRetrieve(optimizedRouteRequest);

            string coordinates = MapboxRouteMappings.MapToMapboxCoordinates(optimizedRouteRequest.Stops);

            MapboxTripResponse mapboxTripResponse =
                await this.mapboxBroker.GetTripResponseAsync(
                    optimizedRouteRequest.Profile,
                    coordinates,
                    optimizedRouteRequest.IsRoundTrip,
                    optimizedRouteRequest.Language,
                    cancellationToken);

            ValidateMapboxTripResponse(mapboxTripResponse);

            return MapToOptimizedRoute(mapboxTripResponse);
        }, cancellationToken);
    }
}
