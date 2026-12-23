// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService : IOsrmRouteMatrixService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmRouteMatrixService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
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

            string coordinates = MapToOsrmCoordinates(
                routeMatrixRequest.Origins.Concat(routeMatrixRequest.Destinations));

            OsrmTableResponse osrmTableResponse =
                await this.osrmBroker.GetTableResponseAsync(
                    routeMatrixRequest.Profile,
                    coordinates,
                    sources: MapToOsrmIndexes(start: 0, originCount),
                    destinations: MapToOsrmIndexes(start: originCount, destinationCount),
                    cancellationToken);

            ValidateOsrmTableResponse(osrmTableResponse);

            return MapToRouteMatrix(osrmTableResponse, originCount, destinationCount);
        }, cancellationToken);
    }
}
