// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService
    {
        public ValueTask ModifyStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
