// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Services.Foundations.Routes;

namespace TerraMap.Navigation.Services.Processings.Routes
{
    internal partial class RouteProcessingService : IRouteProcessingService
    {
        private readonly IRouteService routeService;
        private readonly ILoggingBroker loggingBroker;

        public RouteProcessingService(IRouteService routeService, ILoggingBroker loggingBroker)
        {
            this.routeService = routeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Route> RetrieveFastestRouteAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<Route> routes =
                await this.routeService.RetrieveRoutesAsync(routeRequest, cancellationToken);

            return routes.MinBy(route => route.Duration);
        }, cancellationToken);
    }
}
