// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public partial class MapBaseTests
    {
        private const int Width = 400;
        private const int Height = 300;
        private readonly Mock<ICanvasMapRenderer> canvasMapRendererMock;

        public MapBaseTests()
        {
            this.canvasMapRendererMock = new Mock<ICanvasMapRenderer>();

            this.canvasMapRendererMock.Setup(renderer =>
                renderer.DrawAsync(It.IsAny<SKCanvas>(), It.IsAny<CancellationToken>()))
                    .Returns((SKCanvas canvas, CancellationToken cancellationToken) =>
                    {
                        canvas.Clear(SKColors.Red);

                        return ValueTask.CompletedTask;
                    });
        }

        private static Window ShowWindow(MapBase mapBase)
        {
            var window = new Window
            {
                Width = Width,
                Height = Height,
                Content = mapBase
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();

            return window;
        }

        private static SKColor GetCenterColor(Window window)
        {
            using WriteableBitmap frame = window.CaptureRenderedFrame();
            using var content = new MemoryStream();
            frame.Save(content, new PngBitmapEncoderOptions());
            content.Position = 0;
            using SKBitmap bitmap = SKBitmap.Decode(content);

            return bitmap.GetPixel(Width / 2, Height / 2);
        }

        private void VerifyInitialization(Times times)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()),
                    times);
        }

        private void VerifyTap(Times times)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.TapAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()),
                    times);
        }

        private void VerifyPan(Times times)
        {
            this.canvasMapRendererMock.Verify(renderer =>
                renderer.PanAsync(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<CancellationToken>()),
                    times);
        }
    }
}
