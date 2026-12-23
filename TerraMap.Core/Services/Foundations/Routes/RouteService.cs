// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Routes;

namespace TerraMap.Core.Services.Foundations.Routes
{
    internal partial class RouteService : IRouteService
    {
        private readonly IRouteBroker routeBroker;
        private readonly ILoggingBroker loggingBroker;

        public RouteService(IRouteBroker routeBroker, ILoggingBroker loggingBroker)
        {
            this.routeBroker = routeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteCapabilities> RetrieveRouteCapabilitiesAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.routeBroker.GetRouteCapabilitiesAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteRequestOnRetrieve(routeRequest);

            RouteCapabilities routeCapabilities =
                await this.routeBroker.GetRouteCapabilitiesAsync(cancellationToken);

            ValidateRouteRequestIsSupported(routeRequest, routeCapabilities);

            List<Route> routes =
                await this.routeBroker.GetRoutesAsync(routeRequest, cancellationToken);

            ValidateRoutesExist(routes);

            return routes;
        }, cancellationToken);
    }
}
