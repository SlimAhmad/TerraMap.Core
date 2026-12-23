// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal partial class MapboxRouteMatrixService : IMapboxRouteMatrixService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxRouteMatrixService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteMatrixRequestOnRetrieve(routeMatrixRequest);

            int originCount = routeMatrixRequest.Origins.Count;
            int destinationCount = routeMatrixRequest.Destinations.Count;

            string coordinates = MapToMapboxCoordinates(
                routeMatrixRequest.Origins.Concat(routeMatrixRequest.Destinations));

            MapboxTableResponse mapboxTableResponse =
                await this.mapboxBroker.GetTableResponseAsync(
                    routeMatrixRequest.Profile,
                    coordinates,
                    sources: MapToMapboxIndexes(start: 0, originCount),
                    destinations: MapToMapboxIndexes(start: originCount, destinationCount),
                    cancellationToken);

            ValidateMapboxTableResponse(mapboxTableResponse);

            return MapToRouteMatrix(mapboxTableResponse, originCount, destinationCount);
        }, cancellationToken);
    }
}
