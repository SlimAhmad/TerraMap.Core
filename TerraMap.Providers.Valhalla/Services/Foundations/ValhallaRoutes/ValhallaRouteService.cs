// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService : IValhallaRouteService
    {
        private readonly IValhallaBroker valhallaBroker;
        private readonly ILoggingBroker loggingBroker;

        public ValhallaRouteService(IValhallaBroker valhallaBroker, ILoggingBroker loggingBroker)
        {
            this.valhallaBroker = valhallaBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteRequestOnRetrieve(routeRequest);

            ValhallaRouteResponse valhallaRouteResponse =
                await this.valhallaBroker.PostRouteRequestAsync(
                    MapToValhallaRouteRequest(routeRequest),
                    cancellationToken);

            ValidateValhallaRouteResponse(valhallaRouteResponse);

            return MapToRoutes(valhallaRouteResponse);
        }, cancellationToken);
    }
}
