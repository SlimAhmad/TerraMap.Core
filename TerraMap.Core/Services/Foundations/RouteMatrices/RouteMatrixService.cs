// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.RouteMatrices;

namespace TerraMap.Core.Services.Foundations.RouteMatrices
{
    internal partial class RouteMatrixService : IRouteMatrixService
    {
        private readonly IRouteMatrixBroker routeMatrixBroker;
        private readonly ILoggingBroker loggingBroker;

        public RouteMatrixService(IRouteMatrixBroker routeMatrixBroker, ILoggingBroker loggingBroker)
        {
            this.routeMatrixBroker = routeMatrixBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteMatrixCapabilities> RetrieveRouteMatrixCapabilitiesAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.routeMatrixBroker.GetRouteMatrixCapabilitiesAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteMatrixRequestOnRetrieve(routeMatrixRequest);

            RouteMatrixCapabilities routeMatrixCapabilities =
                await this.routeMatrixBroker.GetRouteMatrixCapabilitiesAsync(cancellationToken);

            ValidateRouteMatrixRequestIsSupported(routeMatrixRequest, routeMatrixCapabilities);

            RouteMatrix routeMatrix =
                await this.routeMatrixBroker.GetRouteMatrixAsync(routeMatrixRequest, cancellationToken);

            return routeMatrix;
        }, cancellationToken);
    }
}
