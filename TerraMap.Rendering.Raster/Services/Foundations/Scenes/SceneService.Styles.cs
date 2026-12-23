// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        public async ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default)
        {
            await this.sceneBroker.UpdateStyleAsync(sceneStyle);
        }
    }
}
