// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private readonly ConcurrentDictionary<string, SceneImage> sceneImages =
            new ConcurrentDictionary<string, SceneImage>();

        public async ValueTask<List<SceneImage>> SelectAllImagesAsync() =>
            this.sceneImages.Values.ToList();

        public async ValueTask UpdateImageAsync(SceneImage sceneImage)
        {
            var image = new Native.PremultipliedRgba8Image(
                Width: (uint)sceneImage.Width,
                Height: (uint)sceneImage.Height,
                Stride: (uint)sceneImage.RowLength,
                Pixels: ImmutableCollectionsMarshal.AsImmutableArray(sceneImage.Pixels));

            await this.map.SetStyleImageAsync(
                sceneImage.Id,
                image,
                new Native.StyleImageOptions { PixelRatio = (float)sceneImage.PixelRatio });

            this.sceneImages[sceneImage.Id] = sceneImage;
        }
    }
}
