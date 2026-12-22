// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.Surfaces;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces
{
    internal partial class SurfaceService : ISurfaceService
    {
        private readonly ISurfaceBroker surfaceBroker;
        private readonly ILoggingBroker loggingBroker;

        public SurfaceService(ISurfaceBroker surfaceBroker, ILoggingBroker loggingBroker)
        {
            this.surfaceBroker = surfaceBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SceneImage> RetrieveSceneImageAsync(
            MapImage mapImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapImageOnRetrieve(mapImage);
            SceneImage maybeSceneImage = await this.surfaceBroker.DecodeImageAsync(mapImage.Content);
            ValidateImageIsDecoded(maybeSceneImage, name: $"Image {mapImage.Id}");
            maybeSceneImage.Id = mapImage.Id;
            maybeSceneImage.PixelRatio = mapImage.PixelRatio;

            return maybeSceneImage;
        },
        cancellationToken);

        public ValueTask ModifyFrameAsync(
            SceneImage sceneImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(sceneImage, name: "Frame");
            await this.surfaceBroker.UpdateFrameAsync(sceneImage);
        },
        cancellationToken);

        public ValueTask DrawFrameAsync(SKCanvas canvas, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(canvas, name: "Canvas");
            await this.surfaceBroker.DrawFrameAsync(canvas);
        },
        cancellationToken);
    }
}
