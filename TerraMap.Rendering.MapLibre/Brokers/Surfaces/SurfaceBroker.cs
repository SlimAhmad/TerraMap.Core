// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Brokers.Surfaces
{
    internal sealed class SurfaceBroker : ISurfaceBroker, IDisposable
    {
        private static readonly SKSamplingOptions samplingOptions =
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);

        private readonly Lock frameLock = new Lock();
        private SKImage frame = SKImage.Create(CreateImageInfo(width: 1, height: 1));
        private SKRect frameBounds = SKRect.Create(width: 1, height: 1);

        public async ValueTask<SceneImage> DecodeImageAsync(byte[] content)
        {
            using SKBitmap bitmap = SKBitmap.Decode(content);
            using SKBitmap maybeBitmap = bitmap?.Copy(SKColorType.Rgba8888);

            return maybeBitmap is null ? null : new SceneImage
            {
                Width = maybeBitmap.Width,
                Height = maybeBitmap.Height,
                RowLength = maybeBitmap.RowBytes,
                Pixels = maybeBitmap.Bytes
            };
        }

        public async ValueTask UpdateFrameAsync(SceneImage sceneImage)
        {
            SKImage newFrame = SKImage.FromPixelCopy(
                CreateImageInfo(sceneImage.Width, sceneImage.Height),
                sceneImage.Pixels,
                sceneImage.RowLength);

            SKRect newFrameBounds = SKRect.Create(
                width: (float)(sceneImage.Width / sceneImage.PixelRatio),
                height: (float)(sceneImage.Height / sceneImage.PixelRatio));

            lock (this.frameLock)
            {
                this.frame.Dispose();
                this.frame = newFrame;
                this.frameBounds = newFrameBounds;
            }
        }

        public async ValueTask DrawFrameAsync(SKCanvas canvas)
        {
            lock (this.frameLock)
            {
                canvas.DrawImage(this.frame, this.frameBounds, samplingOptions);
            }
        }

        public void Dispose() =>
            this.frame.Dispose();

        private static SKImageInfo CreateImageInfo(int width, int height) =>
            new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
    }
}
