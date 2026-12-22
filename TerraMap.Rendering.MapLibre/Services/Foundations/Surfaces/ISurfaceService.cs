// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces
{
    internal interface ISurfaceService
    {
        ValueTask<SceneImage> RetrieveSceneImageAsync(
            MapImage mapImage,
            CancellationToken cancellationToken = default);
        ValueTask ModifyFrameAsync(SceneImage sceneImage, CancellationToken cancellationToken = default);
        ValueTask DrawFrameAsync(SKCanvas canvas, CancellationToken cancellationToken = default);
    }
}
