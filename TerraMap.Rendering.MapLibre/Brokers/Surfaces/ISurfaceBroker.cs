// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Brokers.Surfaces
{
    internal interface ISurfaceBroker
    {
        ValueTask<SceneImage> DecodeImageAsync(byte[] content);
        ValueTask UpdateFrameAsync(SceneImage sceneImage);
        ValueTask DrawFrameAsync(SKCanvas canvas);
    }
}
