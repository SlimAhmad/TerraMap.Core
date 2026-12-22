// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask UpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);
    }
}
