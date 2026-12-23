// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Brokers.Valhallas
{
    internal interface IValhallaBroker
    {
        ValueTask<ValhallaRouteResponse> PostRouteRequestAsync(
            ValhallaRouteRequest valhallaRouteRequest,
            CancellationToken cancellationToken = default);

        ValueTask<ValhallaMatrixResponse> PostMatrixRequestAsync(
            ValhallaMatrixRequest valhallaMatrixRequest,
            CancellationToken cancellationToken = default);

        ValueTask<ValhallaTripResponse> PostTripRequestAsync(
            ValhallaRouteRequest valhallaRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
