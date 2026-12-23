// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes
{
    internal partial class OsrmOptimizedRouteService : IOsrmOptimizedRouteService
    {
        private readonly IOsrmBroker osrmBroker;
        private readonly ILoggingBroker loggingBroker;

        public OsrmOptimizedRouteService(IOsrmBroker osrmBroker, ILoggingBroker loggingBroker)
        {
            this.osrmBroker = osrmBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOptimizedRouteRequestOnRetrieve(optimizedRouteRequest);

            string coordinates = OsrmRouteMappings.MapToOsrmCoordinates(optimizedRouteRequest.Stops);

            OsrmTripResponse osrmTripResponse =
                await this.osrmBroker.GetTripResponseAsync(
                    optimizedRouteRequest.Profile,
                    coordinates,
                    optimizedRouteRequest.IsRoundTrip,
                    cancellationToken);

            ValidateOsrmTripResponse(osrmTripResponse);

            return MapToOptimizedRoute(osrmTripResponse);
        }, cancellationToken);
    }
}
