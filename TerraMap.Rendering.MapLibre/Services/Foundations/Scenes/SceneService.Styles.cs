// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
