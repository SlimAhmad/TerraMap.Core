// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService : IValhallaOptimizedRouteService
    {
        private readonly IValhallaBroker valhallaBroker;
        private readonly ILoggingBroker loggingBroker;

        public ValhallaOptimizedRouteService(IValhallaBroker valhallaBroker, ILoggingBroker loggingBroker)
        {
            this.valhallaBroker = valhallaBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOptimizedRouteRequestOnRetrieve(optimizedRouteRequest);

            ValhallaTripResponse valhallaTripResponse =
                await this.valhallaBroker.PostTripRequestAsync(
                    MapToValhallaRouteRequest(optimizedRouteRequest),
                    cancellationToken);

            ValidateValhallaTripResponse(valhallaTripResponse);

            return MapToOptimizedRoute(valhallaTripResponse, optimizedRouteRequest.Stops.Count);
        }, cancellationToken);
    }
}
