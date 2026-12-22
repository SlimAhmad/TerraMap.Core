// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial interface IWebMapBroker
    {
        ValueTask UpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);
    }
}
