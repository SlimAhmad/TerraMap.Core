// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices
{
    internal partial class ValhallaRouteMatrixService : IValhallaRouteMatrixService
    {
        private readonly IValhallaBroker valhallaBroker;
        private readonly ILoggingBroker loggingBroker;

        public ValhallaRouteMatrixService(IValhallaBroker valhallaBroker, ILoggingBroker loggingBroker)
        {
            this.valhallaBroker = valhallaBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateRouteMatrixRequestOnRetrieve(routeMatrixRequest);

            ValhallaMatrixResponse valhallaMatrixResponse =
                await this.valhallaBroker.PostMatrixRequestAsync(
                    MapToValhallaMatrixRequest(routeMatrixRequest),
                    cancellationToken);

            ValidateValhallaMatrixResponse(valhallaMatrixResponse);

            return MapToRouteMatrix(valhallaMatrixResponse, routeMatrixRequest);
        }, cancellationToken);
    }
}
