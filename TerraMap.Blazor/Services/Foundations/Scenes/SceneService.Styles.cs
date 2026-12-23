// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public async ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default)
        {
            // The browser finishes a change that has begun, so waiting for it keeps the map and .NET in step.
            await this.webMapBroker.UpdateStyleAsync(sceneStyle, CancellationToken.None);
        }
    }
}
