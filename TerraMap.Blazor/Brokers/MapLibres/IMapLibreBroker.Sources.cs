// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial interface IMapLibreBroker
    {
        ValueTask InsertSourceAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);
        ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync();
        ValueTask UpdateSourceAsync(SceneSource sceneSource);
        ValueTask UpdateSourceFeaturesAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);
        ValueTask DeleteSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default);
    }
}
