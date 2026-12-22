// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Orchestrations.Maps
{
    internal interface IMapOrchestrationService
    {
        ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default);

        ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default);
    }
}
